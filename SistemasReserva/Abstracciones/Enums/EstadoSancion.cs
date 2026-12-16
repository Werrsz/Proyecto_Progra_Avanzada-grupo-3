namespace Abstracciones.Enums;

/// <summary>
/// Estado que se muestra de una sanción. No se guarda: se calcula con Activo, FechaFin y FechaLevantada.
/// Activa bloquea reservas; Vencida llegó a su fecha de fin; Levantada la canceló un administrador antes de tiempo.
/// </summary>
public enum EstadoSancion
{
    Activa,
    Vencida,
    Levantada
}
