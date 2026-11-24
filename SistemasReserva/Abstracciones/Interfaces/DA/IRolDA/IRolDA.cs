using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.DA.IRolDA;

/// <summary>Los métodos de consulta devuelven null y los de modificación/eliminación null/false cuando el registro no existe.</summary>
public interface IRolDa
{
    Task<List<Rol>> ListarTodos();
    Task<Rol?> ObtenerRol(int idRol);
    Task<bool> ExisteNombre(string nombre, int? excluirIdRol = null);
    Task<bool> TieneUsuarios(int idRol);
    Task<Rol> CrearRol(Rol rol);
    Task<Rol?> ModificarRol(int idRol, Rol rol);
    Task<bool> EliminarRol(int idRol);
}
