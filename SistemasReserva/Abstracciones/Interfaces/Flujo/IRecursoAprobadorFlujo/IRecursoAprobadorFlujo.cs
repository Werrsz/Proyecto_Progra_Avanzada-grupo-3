using Abstracciones.DTOs.Recurso;

namespace Abstracciones.Interfaces.Flujo.IRecursoAprobadorFlujo;

public interface IRecursoAprobadorFlujo
{
    Task<List<AprobadorRespuestaDto>> ListarPorRecurso(int idRecurso);
    Task<AprobadorRespuestaDto> Asignar(int idRecurso, AprobadorAsignarDto asignacion);
    Task Quitar(int idRecurso, int idUsuario);
}
