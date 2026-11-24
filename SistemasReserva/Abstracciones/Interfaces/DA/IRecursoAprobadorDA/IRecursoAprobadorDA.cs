using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.DA.IRecursoAprobadorDA;

public interface IRecursoAprobadorDa
{
    /// <summary>Incluye el Usuario de cada asignación.</summary>
    Task<List<RecursoAprobador>> ListarPorRecurso(int idRecurso);
    Task<bool> Existe(int idRecurso, int idUsuario);
    Task<int> Contar(int idRecurso);
    Task<RecursoAprobador> Asignar(RecursoAprobador recursoAprobador);
    Task<bool> Quitar(int idRecurso, int idUsuario);
}
