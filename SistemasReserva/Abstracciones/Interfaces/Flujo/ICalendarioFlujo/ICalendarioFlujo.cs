using Abstracciones.DTOs.Recurso;

namespace Abstracciones.Interfaces.Flujo.ICalendarioFlujo;

/// <summary>HU-19: calendario semanal de ocupación de un recurso activo (horarios, reservas activas y bloqueos).</summary>
public interface ICalendarioFlujo
{
    Task<CalendarioSemanaDto> ObtenerSemana(int idRecurso, DateOnly? fechaReferencia);
}
