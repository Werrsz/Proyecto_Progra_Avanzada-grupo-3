using Abstracciones.DTOs.Recurso;

namespace Abstracciones.Interfaces.Flujo.IRecursoCaracteristicaFlujo;

public interface IRecursoCaracteristicaFlujo
{
    Task<List<RecursoCaracteristicaRespuestaDto>> ListarPorRecurso(int idRecurso);
    Task<RecursoCaracteristicaRespuestaDto> Asignar(int idRecurso, RecursoCaracteristicaAsignarDto asignacion);
    Task<RecursoCaracteristicaRespuestaDto> ModificarCantidad(int idRecurso, int idCaracteristica, RecursoCaracteristicaCantidadDto cantidad);
    Task Quitar(int idRecurso, int idCaracteristica);
}
