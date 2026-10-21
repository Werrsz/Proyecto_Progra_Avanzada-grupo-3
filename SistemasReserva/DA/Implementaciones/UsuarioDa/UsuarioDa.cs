using Abstracciones.Interfaces.DA.IUsuarioDA;
using Abstracciones.Modelos;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

namespace DA.Implementaciones.UsuarioDa;

public class UsuarioDa : IUsuarioDa
{
    private readonly ContextoDb _contexto;
    public UsuarioDa(ContextoDb contexto) => _contexto = contexto;
    
    public async Task<List<Usuario>> ListarTodos() => 
        await _contexto.Usuarios.AsNoTracking().ToListAsync(); 

    public async Task<Usuario> ObtenerUsuario(int idUsuario) =>
        await _contexto.Usuarios.AsNoTracking().FirstOrDefaultAsync(x => x.IdUsuario == idUsuario)
        ?? throw new Exception("Usuario no encontrado");

    public async Task<Usuario> CrearUsuario(Usuario usuario)
    {
        _contexto.Usuarios.Add(usuario);
        await _contexto.SaveChangesAsync();
        return usuario;
    }

    public async Task<Usuario> ModificarUsuario(int id, Usuario usuario)
    {
        try
        {
            var usuarioModificar = await _contexto.Usuarios.FindAsync(id);
            if (usuarioModificar is null) throw new Exception("Usuario no encontrado");

            usuarioModificar.Nombre = usuario.Nombre;
            usuarioModificar.Identificacion = usuario.Identificacion;
            usuarioModificar.Correo = usuario.Correo;
            usuarioModificar.PasswordHash = usuario.PasswordHash;
            usuarioModificar.IdRol = usuario.IdRol;
            usuarioModificar.Activo = usuario.Activo;
            await _contexto.SaveChangesAsync();
            return usuarioModificar;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            throw new Exception("Error al modificar usuario", e);
        }
    }

    public async Task<bool> EliminarUsuario(int idUsuario)
    {
        // En la practica no se recomienda eliminar datos, si no activar o desactivar
        // sin embargo por falta de especificacion se aplica el eliminar de la tabla el usuario
        
        // Eliminando de la tabla
        
        try
        {
            var usuarioEliminar = await _contexto.Usuarios.FindAsync(idUsuario);
            if (usuarioEliminar is null) throw new Exception("No se encontro el usuario a eliminar");

            _contexto.Usuarios.Remove(usuarioEliminar);
            await _contexto.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            throw new Exception("Error al eliminar usuario", e);
        }
        
        // Descativando el usuario
        /*
        try
        {
            var usuarioEliminar = await _contexto.Usuarios.FindAsync(idUsuario);
            if (usuarioEliminar is null) throw new Exception("No se encontro el usuario a eliminar");

            usuarioEliminar.Activo = false;
            await _contexto.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine("Error al eliminar usuario: {0}", e);
            throw new Exception(e.Message);
        }
        */
    }
}