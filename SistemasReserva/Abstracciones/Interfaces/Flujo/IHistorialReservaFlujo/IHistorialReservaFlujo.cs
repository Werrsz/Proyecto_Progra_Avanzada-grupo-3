using Abstracciones.DTOs.Reserva;

namespace Abstracciones.Interfaces.Flujo.IHistorialReservaFlujo;

public interface IHistorialReservaFlujo
{
    /// <summary>HU-16 y sección 6.2: historial completo de la reserva en orden cronológico (bitácora y aprobaciones).</summary>
    Task<HistorialReservaDto> ObtenerHistorial(int idReserva);
}
