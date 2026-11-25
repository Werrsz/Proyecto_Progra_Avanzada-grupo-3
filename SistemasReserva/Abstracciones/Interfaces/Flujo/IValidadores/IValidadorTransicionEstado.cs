using Abstracciones.Enums;

namespace Abstracciones.Interfaces.Flujo.IValidadores;

/// <summary>RG-01: solo se permiten ciertas transiciones de estado de una reserva.</summary>
public interface IValidadorTransicionEstado
{
    /// <summary>Lanza ReglaNegocioException ("RG-01") si la transición no está permitida.</summary>
    void Validar(EstadoReserva actual, EstadoReserva nuevo);
}