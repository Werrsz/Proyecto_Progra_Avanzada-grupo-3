using Abstracciones.DTOs.Recurso;

namespace Abstracciones.Interfaces.Flujo.IValidadores;

/// <summary>
/// RN-02: la reserva debe estar dentro del horario del recurso, fuera de los bloqueos,
/// y los asistentes no pueden superar la capacidad.
/// </summary>
public interface IValidadorDisponibilidadRecurso
{
    /// <summary>Evalúa la regla y devuelve el motivo si no se cumple. No lanza por incumplimiento.</summary>
    Task<DisponibilidadRespuestaDto> Evaluar(int idRecurso, DateTime inicio, DateTime fin, int asistentes);

    /// <summary>Lanza ReglaNegocioException("RN-02") si no se cumple. Para usar al crear una reserva.</summary>
    Task Validar(int idRecurso, DateTime inicio, DateTime fin, int asistentes);
}
