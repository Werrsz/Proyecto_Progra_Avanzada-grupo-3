using Abstracciones.Interfaces.DA.IUsuarioDA;
using Abstracciones.Modelos;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Implementaciones.UsuarioDa;

public class UsuarioDa(ContextoDb contexto) : IUsuarioDa
{
    private IQueryable<Usuario> ConRol() => contexto.Usuarios.AsNoTracking().Include(u => u.Rol);

    public async Task<List<Usuario>> ListarTodos() =>
        await ConRol().OrderBy(u => u.Nombre).ToListAsync();

    public async Task<Usuario?> ObtenerUsuario(int idUsuario) =>
        await ConRol().FirstOrDefaultAsync(u => u.IdUsuario == idUsuario);

    public async Task<Usuario?> ObtenerPorCorreo(string correo) =>
        await ConRol().FirstOrDefaultAsync(u => u.Correo == correo);

    public async Task<bool> ExisteCorreo(string correo, int? excluirIdUsuario = null) =>
        await contexto.Usuarios.AnyAsync(u => u.Correo == correo && u.IdUsuario != excluirIdUsuario);

    public async Task<bool> ExisteIdentificacion(string identificacion, int? excluirIdUsuario = null) =>
        await contexto.Usuarios.AnyAsync(u => u.Identificacion == identificacion && u.IdUsuario != excluirIdUsuario);

    public async Task<Usuario> CrearUsuario(Usuario usuario)
    {
        contexto.Usuarios.Add(usuario);
        await contexto.SaveChangesAsync();
        return usuario;
    }

    public async Task<Usuario?> ModificarUsuario(int idUsuario, Usuario usuario)
    {
        var existente = await contexto.Usuarios.FindAsync(idUsuario);
        if (existente is null) return null;

        existente.Nombre = usuario.Nombre;
        existente.Identificacion = usuario.Identificacion;
        existente.Correo = usuario.Correo;
        existente.IdRol = usuario.IdRol;
        existente.Activo = usuario.Activo;
        if (!string.IsNullOrEmpty(usuario.PasswordHash))
            existente.PasswordHash = usuario.PasswordHash;

        await contexto.SaveChangesAsync();
        return existente;
    }

    // En la práctica conviene desactivar (Activo = false, vía ModificarUsuario) en lugar de borrar;
    // el borrado físico se mantiene para el CRUD y falla si el usuario tiene registros que lo referencian.
    public async Task<bool> EliminarUsuario(int idUsuario) =>
        await contexto.Usuarios.Where(u => u.IdUsuario == idUsuario).ExecuteDeleteAsync() > 0;
}
