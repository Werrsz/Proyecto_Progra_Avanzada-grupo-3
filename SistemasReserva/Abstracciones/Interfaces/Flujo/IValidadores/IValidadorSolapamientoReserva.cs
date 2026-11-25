namespace Abstracciones.Interfaces.Flujo.IValidadores;

/// <summary>
/// RN-01: no se puede reservar un recurso si existe otra reserva Aprobada o EnUso que se solape.
/// Dos reservas se solapan si nuevaInicio &lt; existenteFin y nuevaFin &gt; existenteInicio;
/// terminar y empezar a la misma hora no es solapamiento.
/// </summary>
public interface IValidadorSolapamientoReserva
{
    /// <summary>Lanza ReservaSolapadaException (409) si hay choque. excluirIdReserva sirve para revalidar una reserva existente (RG-05).</summary>
    Task Validar(int idRecurso, DateTime inicio, DateTime fin, int? excluirIdReserva = null);
}
