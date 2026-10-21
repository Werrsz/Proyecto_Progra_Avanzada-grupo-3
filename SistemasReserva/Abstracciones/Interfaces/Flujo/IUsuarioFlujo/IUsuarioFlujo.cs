using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.Flujo.IUsuarioFlujo;

public interface IUsuarioFlujo
{
    Task<List<Usuario>> ListarTodos();
    Task<Usuario> ObtenerUsuario(int idUsuario);
    Task<Usuario> CrearUsuario(Usuario usuario);
    Task<Usuario> ModificarUsuario(int id, Usuario usuario);
    Task<bool> EliminarUsuario(int idUsuario);
}