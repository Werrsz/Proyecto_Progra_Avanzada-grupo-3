using Abstracciones.Interfaces.DA.IUsuarioDA;
using Abstracciones.Interfaces.Flujo.IUsuarioFlujo;
using Abstracciones.Modelos;

namespace Flujo.Implementaciones.UsuarioFlujo;

public class UsuarioFlujo : IUsuarioFlujo
{
    private readonly IUsuarioDa _usuarioDa;

    public UsuarioFlujo(IUsuarioDa usuarioDa)
    {
        _usuarioDa = usuarioDa;
    }

    public async Task<List<Usuario>> ListarTodos()
    {
        return await _usuarioDa.ListarTodos();
    }

    public async Task<Usuario> ObtenerUsuario(int idUsuario)
    {
        return await _usuarioDa.ObtenerUsuario(idUsuario);
    }

    public async Task<Usuario> CrearUsuario(Usuario usuario)
    {
        // Se genera un hash aleatorio temporalmente para la contraseña
        usuario.PasswordHash = Guid.NewGuid().ToString("N");
        return await _usuarioDa.CrearUsuario(usuario);
    }

    public async Task<Usuario> ModificarUsuario(int id, Usuario usuario)
    {
        // Si se envía contraseña, se genera un hash aleatorio temporal
        if (!string.IsNullOrWhiteSpace(usuario.PasswordHash))
        {
            usuario.PasswordHash = Guid.NewGuid().ToString("N");
        }

        return await _usuarioDa.ModificarUsuario(id, usuario);
    }

    public async Task<bool> EliminarUsuario(int idUsuario)
    {
        return await _usuarioDa.EliminarUsuario(idUsuario);
    }
}
