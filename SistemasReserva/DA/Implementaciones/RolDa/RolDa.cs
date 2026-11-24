using Abstracciones.Interfaces.DA.IRolDA;
using Abstracciones.Modelos;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Implementaciones.RolDa;

public class RolDa(ContextoDb contexto) : IRolDa
{
    public async Task<List<Rol>> ListarTodos() =>
        await contexto.Roles.AsNoTracking().OrderBy(r => r.Nombre).ToListAsync();

    public async Task<Rol?> ObtenerRol(int idRol) =>
        await contexto.Roles.AsNoTracking().FirstOrDefaultAsync(r => r.IdRol == idRol);

    public async Task<bool> ExisteNombre(string nombre, int? excluirIdRol = null) =>
        await contexto.Roles.AnyAsync(r => r.Nombre == nombre && r.IdRol != excluirIdRol);

    public async Task<bool> TieneUsuarios(int idRol) =>
        await contexto.Usuarios.AnyAsync(u => u.IdRol == idRol);

    public async Task<Rol> CrearRol(Rol rol)
    {
        contexto.Roles.Add(rol);
        await contexto.SaveChangesAsync();
        return rol;
    }

    public async Task<Rol?> ModificarRol(int idRol, Rol rol)
    {
        var existente = await contexto.Roles.FindAsync(idRol);
        if (existente is null) return null;

        existente.Nombre = rol.Nombre;
        await contexto.SaveChangesAsync();
        return existente;
    }

    public async Task<bool> EliminarRol(int idRol) =>
        await contexto.Roles.Where(r => r.IdRol == idRol).ExecuteDeleteAsync() > 0;
}
