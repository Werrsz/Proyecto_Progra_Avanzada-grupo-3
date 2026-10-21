using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.Flujo.IRolFlujo;

public interface IRolFlujo
{
    Task<List<Rol>> ListarTodos();
    Task<Rol> ObtenerRol(int idRol);
    Task<Rol> CrearRol(Rol rol);
    Task<Rol> ModificarRol(int id, Rol rol);
    Task<bool> EliminarRol(int idRol);
}