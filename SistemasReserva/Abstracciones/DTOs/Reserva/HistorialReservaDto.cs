namespace Abstracciones.DTOs.Reserva;

/// <summary>Decisión de un aprobador sobre una reserva, tal como se muestra en el historial.</summary>
public record AprobacionRespuestaDto(
    int IdAprobacion,
    int IdReserva,
    int IdAprobador,
    string Aprobador,
    bool Aprobada,
    string? Comentario,
    DateTime Fecha);

/// <summary>Historial completo de una reserva (HU-16): bitácora de estados y decisiones de aprobación, ambos en orden cronológico.</summary>
public record HistorialReservaDto(
    int IdReserva,
    List<BitacoraRespuestaDto> Bitacora,
    List<AprobacionRespuestaDto> Aprobaciones);
