using Abstracciones.DTOs.Recurso;

namespace Abstracciones.Interfaces.Flujo.IRecursoFlujo;

public interface IRecursoFlujo
{
    Task<List<RecursoRespuestaDto>> ListarTodos();
    Task<RecursoRespuestaDto> ObtenerRecurso(int idRecurso);
    Task<RecursoRespuestaDto> CrearRecurso(RecursoCrearDto recurso);
    Task<RecursoRespuestaDto> ModificarRecurso(int idRecurso, RecursoActualizarDto recurso);
    Task EliminarRecurso(int idRecurso);
}
