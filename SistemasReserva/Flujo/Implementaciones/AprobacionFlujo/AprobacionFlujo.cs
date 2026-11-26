using Abstracciones.DTOs.Reserva;
using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IAprobacionDA;
using Abstracciones.Interfaces.DA.IBitacoraReservaDA;
using Abstracciones.Interfaces.DA.IReservaDA;
using Abstracciones.Interfaces.DA.ITransaccionDA;
using Abstracciones.Interfaces.Flujo.IAprobacionFlujo;
using Abstracciones.Interfaces.Flujo.IValidadores;
using Abstracciones.Modelos;
using Flujo.Mapeos;

namespace Flujo.Implementaciones.AprobacionFlujo;

public class AprobacionFlujo(
    IReservaDa reservaDa,
    IBitacoraReservaDa bitacoraDa,
    IAprobacionDa aprobacionDa,
    ITransaccionDa transaccion,
    IValidadorTransicionEstado validadorTransicion,
    IValidadorAprobacion validadorAprobacion,
    IValidadorDisponibilidadRecurso validadorDisponibilidad,
    IValidadorSolapamientoReserva validadorSolapamiento,
    TimeProvider reloj) : IAprobacionFlujo
{
    public const string CodigoPropiaReserva = "RN-04";
    public const string CodigoAprobacion = "HU-10";
    public const string CodigoCancelacion = "HU-08";

    public async Task<ReservaRespuestaDto> Aprobar(int idAprobador, int idReserva, string? comentario)
    {
        var reserva = await reservaDa.ObtenerReserva(idReserva) ?? throw NoEncontrada(idReserva);

        await ValidarPuedeResolver(idAprobador, reserva);
        validadorTransicion.Validar(reserva.Estado, EstadoReserva.Aprobada); // RG-01

        await transaccion.Ejecutar(async () =>
        {
            await reservaDa.BloquearRecurso(reserva.IdRecurso);

            // RG-05: al aprobar se vuelve a validar horario/bloqueos y el solapamiento.
            await validadorDisponibilidad.Validar(reserva.IdRecurso, reserva.FechaInicio, reserva.FechaFin, reserva.Asistentes);
            await validadorSolapamiento.Validar(reserva.IdRecurso, reserva.FechaInicio, reserva.FechaFin, reserva.IdReserva);

            await CambiarEstado(reserva, EstadoReserva.Aprobada, idAprobador,
                TextoODefecto(comentario, "Reserva aprobada"));
            await RegistrarDecision(reserva.IdReserva, idAprobador, true, comentario);

            return true;
        });

        return (await reservaDa.ObtenerReserva(idReserva))!.ADto();
    }

    public async Task<ReservaRespuestaDto> Rechazar(int idAprobador, int idReserva, string? comentario)
    {
        if (string.IsNullOrWhiteSpace(comentario))
            throw new ReglaNegocioException(CodigoAprobacion, "El rechazo exige un comentario.");

        var reserva = await reservaDa.ObtenerReserva(idReserva) ?? throw NoEncontrada(idReserva);

        await ValidarPuedeResolver(idAprobador, reserva);
        validadorTransicion.Validar(reserva.Estado, EstadoReserva.Rechazada); // RG-01

        await transaccion.Ejecutar(async () =>
        {
            await CambiarEstado(reserva, EstadoReserva.Rechazada, idAprobador, comentario.Trim());
            await RegistrarDecision(reserva.IdReserva, idAprobador, false, comentario);

            return true;
        });

        return (await reservaDa.ObtenerReserva(idReserva))!.ADto();
    }

    public async Task<ReservaRespuestaDto> Cancelar(int idUsuario, int idReserva)
    {
        var reserva = await reservaDa.ObtenerReserva(idReserva) ?? throw NoEncontrada(idReserva);

        if (reserva.IdUsuarioSolicita != idUsuario)
            throw new AccesoDenegadoException("Solo puede cancelar sus propias reservas.");

        validadorTransicion.Validar(reserva.Estado, EstadoReserva.Cancelada); // RG-01

        if (reserva.FechaInicio <= reloj.GetLocalNow().DateTime)
            throw new ReglaNegocioException(CodigoCancelacion, "Solo se puede cancelar hasta antes del inicio de la reserva.");

        await transaccion.Ejecutar(() =>
            CambiarEstado(reserva, EstadoReserva.Cancelada, idUsuario, "Cancelada por el usuario"));

        return (await reservaDa.ObtenerReserva(idReserva))!.ADto();
    }

    /// <summary>RN-04 + RN-09 + "solo reservas Pendientes que aún no empezaron".</summary>
    private async Task ValidarPuedeResolver(int idAprobador, Reserva reserva)
    {
        if (reserva.IdUsuarioSolicita == idAprobador)
            throw new AccesoDenegadoException("Un aprobador no puede resolver su propia reserva."); // RN-04

        if (!await validadorAprobacion.PuedeAprobar(idAprobador, reserva.IdRecurso))
            throw new AccesoDenegadoException("No es responsable de este recurso."); // RN-09

        if (reserva.Estado != EstadoReserva.Pendiente)
            throw new ReglaNegocioException(CodigoAprobacion, "Solo se pueden resolver reservas Pendientes.");

        if (reserva.FechaInicio <= reloj.GetLocalNow().DateTime)
            throw new ReglaNegocioException(CodigoAprobacion, "La reserva ya empezó y no se puede resolver.");
    }

    /// <summary>Cambia el estado con control de concurrencia (versión) y lo anota en la bitácora (RG-02).</summary>
    private async Task<bool> CambiarEstado(Reserva reserva, EstadoReserva nuevo, int idUsuario, string comentario)
    {
        _ = await reservaDa.ActualizarEstado(reserva.IdReserva, nuevo, reserva.Version)
            ?? throw NoEncontrada(reserva.IdReserva);

        await bitacoraDa.Registrar(new BitacoraReserva
        {
            IdReserva = reserva.IdReserva,
            IdUsuario = idUsuario,
            EstadoAnterior = reserva.Estado,
            EstadoNuevo = nuevo,
            Comentario = comentario,
            Fecha = reloj.GetUtcNow().UtcDateTime
        });

        return true;
    }

    /// <summary>Guarda la decisión del aprobador (quién, qué decidió, comentario y cuándo).</summary>
    private Task<Aprobacion> RegistrarDecision(int idReserva, int idAprobador, bool aprobada, string? comentario) =>
        aprobacionDa.Registrar(new Aprobacion
        {
            IdReserva = idReserva,
            IdAprobador = idAprobador,
            Aprobada = aprobada,
            Comentario = string.IsNullOrWhiteSpace(comentario) ? null : comentario.Trim(),
            Fecha = reloj.GetUtcNow().UtcDateTime
        });

    private static string TextoODefecto(string? texto, string defecto) =>
        string.IsNullOrWhiteSpace(texto) ? defecto : texto.Trim();

    private static NoEncontradoException NoEncontrada(int idReserva) => new($"No existe la reserva {idReserva}.");
}