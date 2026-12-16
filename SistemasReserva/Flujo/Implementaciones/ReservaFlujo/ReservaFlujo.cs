using Abstracciones.DTOs.Reserva;
using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IBitacoraReservaDA;
using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Interfaces.DA.IReservaDA;
using Abstracciones.Interfaces.DA.ITransaccionDA;
using Abstracciones.Interfaces.Flujo.IReservaFlujo;
using Abstracciones.Interfaces.Flujo.IValidadores;
using Abstracciones.Modelos;
using Flujo.Mapeos;

namespace Flujo.Implementaciones.ReservaFlujo;

public class ReservaFlujo(
    IReservaDa reservaDa,
    IBitacoraReservaDa bitacoraDa,
    IRecursoDa recursoDa,
    ITransaccionDa transaccion,
    IValidadorDisponibilidadRecurso validadorDisponibilidad,
    IValidadorLimitesReserva validadorLimites,
    IValidadorSolapamientoReserva validadorSolapamiento,
    IValidadorSancionActiva validadorSancion,
    TimeProvider reloj) : IReservaFlujo
{
    /// <summary>Código para las validaciones propias de la historia de usuario 6 que no son una regla RN.</summary>
    public const string CodigoValidacion = "HU-06";

    public async Task<ReservaRespuestaDto> CrearReserva(int idUsuario, ReservaCrearDto dto)
    {
        if (dto.Inicio < reloj.GetLocalNow().DateTime)
            throw new ReglaNegocioException(CodigoValidacion, "La reserva no puede empezar en el pasado.");

        await validadorSancion.Validar(idUsuario); // RN-06: usuario sancionado no puede reservar (403).

        var recurso = await recursoDa.ObtenerRecurso(dto.IdRecurso)
                      ?? throw new NoEncontradoException($"No existe el recurso {dto.IdRecurso}.");

        // Todo ocurre en una transacción. Primero se bloquea el recurso: dos reservas simultáneas del mismo
        // recurso se turnan (RG-04), y la segunda ve la primera al validar RN-01 y recibe 409.
        var idReserva = await transaccion.Ejecutar(async () =>
        {
            await reservaDa.BloquearRecurso(dto.IdRecurso);

            // Primero las validaciones que dan 400 y al final el solapamiento, que da 409.
            await validadorDisponibilidad.Validar(dto.IdRecurso, dto.Inicio, dto.Fin, dto.Asistentes); // RN-02
            await validadorLimites.Validar(idUsuario, recurso.Tipo, dto.Inicio, dto.Fin);              // RN-03
            await validadorSolapamiento.Validar(dto.IdRecurso, dto.Inicio, dto.Fin);                   // RN-01

            var estado = recurso.RequiereAprobacion ? EstadoReserva.Pendiente : EstadoReserva.Aprobada;
            var ahora = reloj.GetUtcNow().UtcDateTime;

            var creada = await reservaDa.CrearReserva(new Reserva
            {
                IdRecurso = dto.IdRecurso,
                IdUsuarioSolicita = idUsuario,
                FechaInicio = dto.Inicio,
                FechaFin = dto.Fin,
                Asistentes = dto.Asistentes,
                Motivo = dto.Motivo?.Trim(),
                Estado = estado,
                FechaCreacion = ahora
            });

            // RG-02: la creación también queda en la bitácora, con estado anterior vacío.
            await bitacoraDa.Registrar(new BitacoraReserva
            {
                IdReserva = creada.IdReserva,
                IdUsuario = idUsuario,
                EstadoAnterior = null,
                EstadoNuevo = estado,
                Comentario = "Reserva creada",
                Fecha = ahora
            });

            return creada.IdReserva;
        });

        return (await reservaDa.ObtenerReserva(idReserva))!.ADto();
    }

    public async Task<ReservaRespuestaDto> ObtenerReserva(int idUsuarioSolicitante, bool puedeVerTodas, int idReserva)
    {
        var reserva = await reservaDa.ObtenerReserva(idReserva) ?? throw NoEncontrada(idReserva);

        if (!puedeVerTodas && reserva.IdUsuarioSolicita != idUsuarioSolicitante)
            throw new AccesoDenegadoException("Solo puede consultar sus propias reservas.");

        return reserva.ADto();
    }

    public async Task<List<BitacoraRespuestaDto>> ObtenerBitacora(int idReserva)
    {
        if (await reservaDa.ObtenerReserva(idReserva) is null) throw NoEncontrada(idReserva);

        return (await bitacoraDa.ListarPorReserva(idReserva)).Select(b => b.ADto()).ToList();
    }

    private static NoEncontradoException NoEncontrada(int idReserva) => new($"No existe la reserva {idReserva}.");
}
