using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.DA.IUsuarioDA;

public interface IUsuarioDa
{
    Task<List<Usuario>> ListarTodos();
    Task<Usuario> ObtenerUsuario(int idUsuario);
    Task<Usuario> CrearUsuario(Usuario usuario);
    Task<Usuario> ModificarUsuario(int id, Usuario usuario);
    Task<bool> EliminarUsuario(int idUsuario);
}