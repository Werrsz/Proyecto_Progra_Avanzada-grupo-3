using Abstracciones.DTOs.Reserva;
using Abstracciones.Modelos;

namespace Flujo.Mapeos;

/// <summary>Conversión de reservas y bitácora a DTOs (en un archivo aparte de Mapeos.cs para no chocar al unir ramas).</summary>
public static class MapeosReserva
{
    public static ReservaRespuestaDto ADto(this Reserva r) => new(
        r.IdReserva,
        r.IdRecurso,
        r.Recurso?.Codigo ?? string.Empty,
        r.Recurso?.Nombre ?? string.Empty,
        r.IdUsuarioSolicita,
        r.Usuario?.Nombre ?? string.Empty,
        r.FechaInicio,
        r.FechaFin,
        r.Asistentes,
        r.Motivo,
        r.Estado,
        r.FechaCreacion,
        Convert.ToBase64String(r.Version ?? []));

    public static BitacoraRespuestaDto ADto(this BitacoraReserva b) => new(
        b.IdBitacora,
        b.IdReserva,
        b.IdUsuario,
        b.Usuario?.Nombre ?? "Sistema",
        b.EstadoAnterior,
        b.EstadoNuevo,
        b.Comentario,
        b.Fecha);
}
