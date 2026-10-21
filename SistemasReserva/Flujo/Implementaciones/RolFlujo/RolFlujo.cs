using Abstracciones.Interfaces.DA.IRolDA;
using Abstracciones.Interfaces.Flujo.IRolFlujo;
using Abstracciones.Modelos;

namespace Flujo.Implementaciones.RolFlujo;

public class RolFlujo : IRolFlujo
{
    private readonly IRolDa _rolDa;

    public RolFlujo(IRolDa rolDa)
    {
        _rolDa = rolDa;
    }

    public async Task<List<Rol>> ListarTodos()
    {
        return await _rolDa.ListarTodos();
    }

    public async Task<Rol> ObtenerRol(int idRol)
    {
        return await _rolDa.ObtenerRol(idRol);
    }

    public async Task<Rol> CrearRol(Rol rol)
    {
        return await _rolDa.CrearRol(rol);
    }

    public async Task<Rol> ModificarRol(int id, Rol rol)
    {
        return await _rolDa.ModificarRol(id, rol);
    }

    public async Task<bool> EliminarRol(int idRol)
    {
        return await _rolDa.EliminarRol(idRol);
    }
}
