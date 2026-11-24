using Abstracciones.DTOs.Usuario;

namespace Abstracciones.Interfaces.Flujo.IUsuarioFlujo;

public interface IUsuarioFlujo
{
    Task<List<UsuarioRespuestaDto>> ListarTodos();
    Task<UsuarioRespuestaDto> ObtenerUsuario(int idUsuario);
    Task<UsuarioRespuestaDto> CrearUsuario(UsuarioCrearDto usuario);
    Task<UsuarioRespuestaDto> ModificarUsuario(int idUsuario, UsuarioActualizarDto usuario);
    Task EliminarUsuario(int idUsuario);
}
