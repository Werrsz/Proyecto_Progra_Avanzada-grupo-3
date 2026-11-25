namespace Abstracciones.Excepciones;

/// <summary>
/// RN-01: el horario choca con una reserva Aprobada o EnUso del mismo recurso. Es un ConflictoException,
/// así que el manejador global la responde como 409 sin cambios.
/// </summary>
public class ReservaSolapadaException(string mensaje) : ConflictoException(mensaje);
