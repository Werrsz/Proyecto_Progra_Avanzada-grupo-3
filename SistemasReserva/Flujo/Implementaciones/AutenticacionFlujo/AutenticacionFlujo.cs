using Abstracciones.DTOs.Autenticacion;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IUsuarioDA;
using Abstracciones.Interfaces.Flujo.IAutenticacionFlujo;
using Abstracciones.Interfaces.Servicios;

namespace Flujo.Implementaciones.AutenticacionFlujo;

public class AutenticacionFlujo(IUsuarioDa usuarioDa, IHasherContrasena hasher, IGeneradorToken generadorToken)
    : IAutenticacionFlujo
{
    public async Task<SesionDto> IniciarSesion(LoginDto login)
    {
        var usuario = await usuarioDa.ObtenerPorCorreo(login.Correo.Trim().ToLowerInvariant());

        // Mismo error para correo inexistente y contraseña incorrecta: no revela qué correos existen.
        if (usuario is null || !hasher.Verificar(usuario.PasswordHash, login.Contrasena))
            throw new CredencialesInvalidasException();

        if (!usuario.Activo)
            throw new AccesoDenegadoException("El usuario está desactivado.");

        var token = generadorToken.Generar(usuario);
        return new SesionDto(token.Token, token.ExpiraUtc, usuario.IdUsuario, usuario.Nombre, usuario.Correo,
            usuario.Rol?.Nombre ?? string.Empty);
    }
}
