namespace Abstracciones.Interfaces.Flujo.IValidadores;

/// <summary>
/// RN-09 (regla adicional del grupo): un recurso inactivo no admite reservas nuevas; las reservas existentes se mantienen
/// y el administrador debe confirmar la desactivación si el recurso tiene reservas activas futuras.
/// </summary>
public interface IValidadorDesactivacionRecurso
{
    /// <summary>
    /// Lanza ConfirmacionRequeridaException (409) si el recurso tiene reservas Pendientes o Aprobadas que aún no empiezan
    /// y la desactivación no fue confirmada. Si no hay reservas afectadas, o ya se confirmó, no hace nada.
    /// </summary>
    Task Validar(int idRecurso, bool confirmado);
}
