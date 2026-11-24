using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.DA.IRecursoDA;

/// <summary>Las consultas incluyen características, horarios, bloqueos y aprobadores.</summary>
public interface IRecursoDa
{
    Task<List<Recurso>> ListarTodos();
    Task<Recurso?> ObtenerRecurso(int idRecurso);
    Task<bool> ExisteCodigo(string codigo, int? excluirIdRecurso = null);

    /// <summary>Guarda el recurso junto con los aprobadores que traiga en su colección.</summary>
    Task<Recurso> CrearRecurso(Recurso recurso);

    /// <summary>Modifica solo los datos propios del recurso, no sus colecciones.</summary>
    Task<Recurso?> ModificarRecurso(int idRecurso, Recurso recurso);
    Task<bool> EliminarRecurso(int idRecurso);
}
