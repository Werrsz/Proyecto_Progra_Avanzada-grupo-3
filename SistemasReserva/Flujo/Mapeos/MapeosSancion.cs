using Abstracciones.DTOs.Sancion;
using Abstracciones.Enums;
using Abstracciones.Modelos;

namespace Flujo.Mapeos;

/// <summary>Conversión de sanciones y registros en revisión a DTOs (archivo aparte para no chocar al unir ramas).</summary>
public static class MapeosSancion
{
    /// <summary>El estado se calcula con "ahora": una sanción que llegó a su fecha de fin ya es Vencida aunque la tarea aún no la marque.</summary>
    public static EstadoSancion CalcularEstado(this Sancion s, DateTime ahora)
    {
        if (s.FechaLevantada is not null) return EstadoSancion.Levantada;
        return s.Activo && s.FechaFin > ahora ? EstadoSancion.Activa : EstadoSancion.Vencida;
    }

    public static SancionRespuestaDto ADto(this Sancion s, DateTime ahora) => new(
        s.IdSancion,
        s.IdSancionado,
        s.Sancionado?.Nombre ?? string.Empty,
        s.Sancionado?.Correo ?? string.Empty,
        s.Tipo,
        s.Motivo,
        s.FechaInicio,
        s.FechaFin,
        s.CalcularEstado(ahora),
        s.IdRegistro,
        s.IdSancionador,
        s.Sancionador?.Nombre ?? "Sistema",
        s.IdUsuarioLevanto,
        s.UsuarioLevanto?.Nombre,
        s.FechaLevantada);

    public static RegistroRevisionRespuestaDto ARevisionDto(this RegistroDeUso r) => new(
        r.IdRegistro,
        r.IdReserva,
        r.Reserva?.IdUsuarioSolicita ?? 0,
        r.Reserva?.Usuario?.Nombre ?? string.Empty,
        r.Reserva?.Recurso?.Nombre ?? string.Empty,
        r.EstadoDevolucion,
        r.Observacion,
        r.Devolucion);
}
