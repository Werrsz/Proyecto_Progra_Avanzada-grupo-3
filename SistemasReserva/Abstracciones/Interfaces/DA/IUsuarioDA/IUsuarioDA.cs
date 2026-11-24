using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.DA.IUsuarioDA;

/// <summary>Las consultas incluyen el Rol del usuario.</summary>
public interface IUsuarioDa
{
    Task<List<Usuario>> ListarTodos();
    Task<Usuario?> ObtenerUsuario(int idUsuario);
    Task<Usuario?> ObtenerPorCorreo(string correo);
    Task<bool> ExisteCorreo(string correo, int? excluirIdUsuario = null);
    Task<bool> ExisteIdentificacion(string identificacion, int? excluirIdUsuario = null);
    Task<Usuario> CrearUsuario(Usuario usuario);

    /// <summary>Si usuario.PasswordHash viene vacío se conserva la contraseña actual.</summary>
    Task<Usuario?> ModificarUsuario(int idUsuario, Usuario usuario);
    Task<bool> EliminarUsuario(int idUsuario);
}
