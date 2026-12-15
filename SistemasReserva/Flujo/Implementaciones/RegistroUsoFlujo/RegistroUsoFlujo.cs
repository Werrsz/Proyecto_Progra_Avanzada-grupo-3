using Abstracciones.DTOs.RegistroUso;
using Abstracciones.DTOs.Reserva;
using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IBitacoraReservaDA;
using Abstracciones.Interfaces.DA.IRegistroUsoDA;
using Abstracciones.Interfaces.DA.IReservaConsultaDA;
using Abstracciones.Interfaces.DA.IReservaDA;
using Abstracciones.Interfaces.DA.ITransaccionDA;
using Abstracciones.Interfaces.Flujo.IRegistroUsoFlujo;
using Abstracciones.Interfaces.Flujo.IValidadores;
using Abstracciones.Modelos;
using Abstracciones.Opciones;
using Flujo.Mapeos;

namespace Flujo.Implementaciones.RegistroUsoFlujo;

/// <summary>Entrega y devolución de recursos en Recepción (HU-11 y HU-12). Cada cambio queda en la bitácora (RG-02).</summary>
public class RegistroUsoFlujo(
    IReservaDa reservaDa,
    IBitacoraReservaDa bitacoraDa,
    IRegistroUsoDa registroDa,
    IReservaConsultaDa consultaDa,
    ITransaccionDa transaccion,
    IValidadorTransicionEstado validadorTransicion,
    RecepcionOpciones opciones,
    TimeProvider reloj) : IRegistroUsoFlujo
{
    public const string CodigoEntrega = "HU-11";
    public const string CodigoDevolucion = "HU-12";

    private const int TamanoMaximo = 50;
    private const int LargoMaximoComentario = 500;

    public async Task<RegistroUsoRespuestaDto> RegistrarEntrega(int idRecepcion, int idReserva)
    {
        var reserva = await reservaDa.ObtenerReserva(idReserva) ?? throw NoEncontrada(idReserva);

        // RG-01 + HU-11: solo una reserva Aprobada puede pasar a EnUso.
        validadorTransicion.Validar(reserva.Estado, EstadoReserva.EnUso);

        // HU-11: la entrega se registra desde la hora de inicio hasta la tolerancia (15 minutos por defecto) después.
        var ahora = reloj.GetLocalNow().DateTime;
        var limite = reserva.FechaInicio.AddMinutes(opciones.MinutosTolerancia);

        if (ahora < reserva.FechaInicio)
            throw new ReglaNegocioException(CodigoEntrega,
                $"La entrega se puede registrar desde el inicio de la reserva ({Formatos.FechaHora(reserva.FechaInicio)}).");

        if (ahora > limite)
            throw new ReglaNegocioException(CodigoEntrega,
                $"El plazo para registrar la entrega venció a las {Formatos.Hora(TimeOnly.FromDateTime(limite))} " +
                $"({opciones.MinutosTolerancia} minutos después del inicio).");

        await transaccion.Ejecutar(async () =>
        {
            // Primero el cambio de estado: si otro usuario o la tarea automática cambió la reserva, falla con 409.
            _ = await reservaDa.ActualizarEstado(idReserva, EstadoReserva.EnUso, reserva.Version)
                ?? throw NoEncontrada(idReserva);

            var ahoraUtc = reloj.GetUtcNow().UtcDateTime;

            await bitacoraDa.Registrar(new BitacoraReserva
            {
                IdReserva = idReserva,
                IdUsuario = idRecepcion,
                EstadoAnterior = reserva.Estado,
                EstadoNuevo = EstadoReserva.EnUso,
                Comentario = "Entrega registrada",
                Fecha = ahoraUtc
            });

            await registroDa.Registrar(new RegistroDeUso
            {
                IdReserva = idReserva,
                IdUsuarioRecepcion = idRecepcion,
                Entrega = ahoraUtc
            });

            return true;
        });

        return await ObtenerPorReserva(idReserva);
    }

    public async Task<RegistroUsoRespuestaDto> RegistrarDevolucion(int idRecepcion, int idReserva, DevolucionRegistrarDto devolucion)
    {
        var reserva = await reservaDa.ObtenerReserva(idReserva) ?? throw NoEncontrada(idReserva);

        // RG-01 + HU-12: solo una reserva EnUso pasa a Completada.
        validadorTransicion.Validar(reserva.Estado, EstadoReserva.Completada);

        var observacion = string.IsNullOrWhiteSpace(devolucion.Observacion) ? null : devolucion.Observacion.Trim();
        var requiereRevision = devolucion.Estado != EstadoDevolucion.Conforme;

        // HU-12 / RN-07: Dañado o Incompleto exigen una observación y quedan marcados para revisión.
        if (requiereRevision && observacion is null)
            throw new ReglaNegocioException(CodigoDevolucion,
                "La observación es obligatoria cuando la devolución es Dañada o Incompleta.");

        var registro = await registroDa.ObtenerPorReserva(idReserva) ?? throw SinEntrega(idReserva);

        await transaccion.Ejecutar(async () =>
        {
            _ = await reservaDa.ActualizarEstado(idReserva, EstadoReserva.Completada, reserva.Version)
                ?? throw NoEncontrada(idReserva);

            var ahoraUtc = reloj.GetUtcNow().UtcDateTime;

            _ = await registroDa.RegistrarDevolucion(registro.IdRegistro, ahoraUtc, devolucion.Estado, observacion, requiereRevision)
                ?? throw SinEntrega(idReserva);

            await bitacoraDa.Registrar(new BitacoraReserva
            {
                IdReserva = idReserva,
                IdUsuario = idRecepcion,
                EstadoAnterior = reserva.Estado,
                EstadoNuevo = EstadoReserva.Completada,
                Comentario = ComentarioDevolucion(devolucion.Estado, observacion),
                Fecha = ahoraUtc
            });

            return true;
        });

        return await ObtenerPorReserva(idReserva);
    }

    public async Task<RegistroUsoRespuestaDto> ObtenerPorReserva(int idReserva) =>
        (await registroDa.ObtenerPorReserva(idReserva) ?? throw SinEntrega(idReserva)).ADto();

    public Task<PaginaDto<ReservaRespuestaDto>> ListarPendientesDeEntrega(ReservaFiltroDto filtro) =>
        Listar(filtro, EstadoReserva.Aprobada);

    public Task<PaginaDto<ReservaRespuestaDto>> ListarPendientesDeDevolucion(ReservaFiltroDto filtro) =>
        Listar(filtro, EstadoReserva.EnUso);

    /// <summary>Las más próximas a empezar primero: es lo que Recepción necesita atender antes.</summary>
    private async Task<PaginaDto<ReservaRespuestaDto>> Listar(ReservaFiltroDto filtro, EstadoReserva estado)
    {
        var pagina = Math.Max(1, filtro.Pagina);
        var tamano = Math.Clamp(filtro.Tamano, 1, TamanoMaximo);

        var (reservas, total) = await consultaDa.Listar(new ReservaConsulta(
            IdSolicitante: null,
            IdAprobador: null,
            ExcluirSolicitante: null,
            Estado: estado,
            Buscar: filtro.Buscar,
            Ascendente: true,
            Pagina: pagina,
            Tamano: tamano));

        return new PaginaDto<ReservaRespuestaDto>(reservas.Select(r => r.ADto()).ToList(), total, pagina, tamano);
    }

    private static string ComentarioDevolucion(EstadoDevolucion estado, string? observacion)
    {
        var texto = estado switch
        {
            EstadoDevolucion.Conforme => "Devolución conforme",
            EstadoDevolucion.Danado => "Devolución dañada",
            _ => "Devolución incompleta"
        };

        if (observacion is null) return texto;

        var completo = $"{texto}: {observacion}";
        return completo.Length <= LargoMaximoComentario ? completo : completo[..LargoMaximoComentario];
    }

    private static NoEncontradoException NoEncontrada(int idReserva) => new($"No existe la reserva {idReserva}.");

    private static NoEncontradoException SinEntrega(int idReserva) =>
        new($"La reserva {idReserva} no tiene un registro de entrega.");
}
