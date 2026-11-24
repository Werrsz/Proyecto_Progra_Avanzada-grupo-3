using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.DA.IBloqueoDA;

public interface IBloqueoDa
{
    Task<List<Bloqueo>> ListarPorRecurso(int idRecurso);
    Task<Bloqueo?> ObtenerBloqueo(int idRecurso, int idBloqueo);

    /// <summary>Bloqueos del recurso que se cruzan con el rango [inicio, fin).</summary>
    Task<List<Bloqueo>> ListarSolapados(int idRecurso, DateTime inicio, DateTime fin);
    Task<Bloqueo> CrearBloqueo(Bloqueo bloqueo);
    Task<Bloqueo?> ModificarBloqueo(int idRecurso, int idBloqueo, Bloqueo bloqueo);
    Task<bool> EliminarBloqueo(int idRecurso, int idBloqueo);
}
