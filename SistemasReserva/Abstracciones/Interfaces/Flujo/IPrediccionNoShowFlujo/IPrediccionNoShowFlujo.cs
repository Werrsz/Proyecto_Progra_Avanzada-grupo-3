using Abstracciones.DTOs.Reserva;

namespace Abstracciones.Interfaces.Flujo.IPrediccionNoShowFlujo;

/// <summary>HU-18: calcula de forma informativa la probabilidad de NoShow de una reserva con ML.NET.</summary>
public interface IPrediccionNoShowFlujo
{
    Task<RiesgoNoShowDto> PredecirRiesgo(int idReserva);
}
