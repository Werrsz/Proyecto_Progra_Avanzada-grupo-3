using Abstracciones.Interfaces.DA.IRolDA;
using Abstracciones.Modelos;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Implementaciones.RolDa;

public class RolDa : IRolDa
{
    private readonly ContextoDb _contexto;
    public RolDa(ContextoDb contexto) => _contexto = contexto;

    public async Task<List<Rol>> ListarTodos() =>
        await _contexto.Rols.AsNoTracking().ToListAsync();

    public async Task<Rol> ObtenerRol(int idRol) =>
        await _contexto.Rols.AsNoTracking().FirstOrDefaultAsync(x => x.IdRol == idRol)
        ?? throw new Exception("Rol no encontrado");

    public async Task<Rol> CrearRol(Rol rol)
    {
        _contexto.Rols.Add(rol);
        await _contexto.SaveChangesAsync();
        return rol;
    }

    public async Task<Rol> ModificarRol(int id, Rol rol)
    {
        try
        {
            var rolModificar = await _contexto.Rols.FindAsync(id);
            if (rolModificar is null) throw new Exception("Rol no encontrado");

            rolModificar.Nombre = rol.Nombre;
            await _contexto.SaveChangesAsync();
            return rolModificar;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            throw new Exception("Error al modificar rol", e);
        }
    }

    public async Task<bool> EliminarRol(int idRol)
    {
        try
        {
            var rolEliminar = await _contexto.Rols.FindAsync(idRol);
            if (rolEliminar is null) throw new Exception("No se encontro el rol a eliminar");

            _contexto.Rols.Remove(rolEliminar);
            await _contexto.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            throw new Exception("Error al eliminar rol", e);
        }
    }
}
