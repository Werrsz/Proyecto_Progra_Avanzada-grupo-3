namespace Abstracciones.Excepciones;

/// <summary>
/// RN-09: la operación afecta a reservas existentes y el administrador debe confirmarla de forma explícita.
/// Es un ConflictoException, así que el manejador global la responde como 409; además agrega al ProblemDetails
/// los datos "requiereConfirmacion" y "reservasAfectadas" para que la interfaz pida la confirmación.
/// </summary>
public class ConfirmacionRequeridaException(string mensaje, int reservasAfectadas) : ConflictoException(mensaje)
{
    public int ReservasAfectadas { get; } = reservasAfectadas;
}
