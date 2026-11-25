using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.Flujo.IValidadores;

namespace Flujo.Implementaciones.Validadores;

/// <summary>RG-01: solo se permiten ciertas transiciones de estado de una reserva.</summary>
public class ValidadorTransicionEstado : IValidadorTransicionEstado
{
    public const string CodigoRegla = "RG-01";

    private static readonly Dictionary<EstadoReserva, EstadoReserva[]> Permitidas = new()
    {
        [EstadoReserva.Pendiente] = [EstadoReserva.Aprobada, EstadoReserva.Rechazada, EstadoReserva.Cancelada],
        [EstadoReserva.Aprobada] = [EstadoReserva.EnUso, EstadoReserva.Cancelada, EstadoReserva.NoShow],
        [EstadoReserva.EnUso] = [EstadoReserva.Completada]
    };

    public void Validar(EstadoReserva actual, EstadoReserva nuevo)
    {
        if (Permitidas.TryGetValue(actual, out var destinos) && destinos.Contains(nuevo))
            return;

        throw new ReglaNegocioException(CodigoRegla,
            $"No se puede pasar una reserva de {actual} a {nuevo}.");
    }
}