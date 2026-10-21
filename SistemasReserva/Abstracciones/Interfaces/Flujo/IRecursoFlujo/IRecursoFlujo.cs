using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.Flujo.IRecursoFlujo;

public interface IRecursoFlujo
{
    Task<List<Recurso>> ListarTodos();
    Task<Recurso> ObtenerRecurso(int id);
    Task<Recurso> CrearRecurso(Recurso recurso);
    Task<Recurso> ModificarRecurso(int id, Recurso recurso);
    Task<bool> EliminarRecurso(int id);
    
}