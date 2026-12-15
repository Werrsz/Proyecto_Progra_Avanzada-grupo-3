namespace Abstracciones.Interfaces.Flujo.ITareaReservasFlujo;

/// <summary>
/// Reglas que se ejecutan por tiempo (RN-05 y RN-08). El BackgroundService del API pide los ids candidatos y luego
/// procesa cada uno en un alcance (scope) propio, así un fallo en una reserva no afecta a las demás.
/// Todas las operaciones son idempotentes: si la reserva ya cambió de estado, no se hace nada y no se duplica la bitácora.
/// </summary>
public interface ITareaReservasFlujo
{
    /// <summary>Ids de reservas Aprobadas a las que ya se les venció el plazo de entrega.</summary>
    Task<List<int>> ObtenerReservasSinEntrega();

    /// <summary>RN-05: pasa la reserva a NoShow si sigue Aprobada y venció el plazo. Devuelve true si la cambió.</summary>
    Task<bool> MarcarNoShow(int idReserva);

    /// <summary>Ids de reservas Pendientes cuya hora de inicio ya llegó.</summary>
    Task<List<int>> ObtenerPendientesVencidas();

    /// <summary>RN-08: cancela la reserva con "Expirada sin resolver" si sigue Pendiente y su inicio llegó. Devuelve true si la cambió.</summary>
    Task<bool> ExpirarPendiente(int idReserva);
}
