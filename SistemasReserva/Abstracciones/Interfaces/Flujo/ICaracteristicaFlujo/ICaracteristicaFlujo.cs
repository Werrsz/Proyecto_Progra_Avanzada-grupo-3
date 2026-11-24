using Abstracciones.DTOs.Caracteristica;

namespace Abstracciones.Interfaces.Flujo.ICaracteristicaFlujo;

public interface ICaracteristicaFlujo
{
    Task<List<CaracteristicaRespuestaDto>> ListarTodas();
    Task<CaracteristicaRespuestaDto> ObtenerCaracteristica(int idCaracteristica);
    Task<CaracteristicaRespuestaDto> CrearCaracteristica(CaracteristicaGuardarDto caracteristica);
    Task<CaracteristicaRespuestaDto> ModificarCaracteristica(int idCaracteristica, CaracteristicaGuardarDto caracteristica);
    Task EliminarCaracteristica(int idCaracteristica);
}
