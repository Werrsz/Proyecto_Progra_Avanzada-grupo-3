using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.DA.IRecursoCaracteristicaDA;

public interface IRecursoCaracteristicaDa
{
    Task<List<RecursoCaracteristica>> ListarPorRecurso(int idRecurso);
    Task<RecursoCaracteristica?> Obtener(int idRecurso, int idCaracteristica);
    Task<RecursoCaracteristica> Asignar(RecursoCaracteristica recursoCaracteristica);
    Task<RecursoCaracteristica?> ModificarCantidad(int idRecurso, int idCaracteristica, int cantidad);
    Task<bool> Quitar(int idRecurso, int idCaracteristica);
}
