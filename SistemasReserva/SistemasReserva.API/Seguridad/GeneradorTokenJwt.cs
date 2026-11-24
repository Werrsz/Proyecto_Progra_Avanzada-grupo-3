using System.Security.Claims;
using System.Text;
using Abstracciones.Interfaces.Servicios;
using Abstracciones.Modelos;
using Abstracciones.Opciones;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace SistemasReserva.API.Seguridad;

public class GeneradorTokenJwt(IOptions<JwtOpciones> opciones, TimeProvider reloj) : IGeneradorToken
{
    private readonly JwtOpciones _opciones = opciones.Value;

    public TokenGenerado Generar(Usuario usuario)
    {
        var expira = reloj.GetUtcNow().UtcDateTime.AddMinutes(_opciones.MinutosExpiracion);
        var credenciales = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opciones.Clave)), SecurityAlgorithms.HmacSha256);

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _opciones.Emisor,
            Audience = _opciones.Audiencia,
            Expires = expira,
            SigningCredentials = credenciales,
            Subject = new ClaimsIdentity(
            [
                new Claim(ClaimsJwt.IdUsuario, usuario.IdUsuario.ToString()),
                new Claim(ClaimsJwt.Nombre, usuario.Nombre),
                new Claim(ClaimsJwt.Correo, usuario.Correo),
                new Claim(ClaimsJwt.Rol, usuario.Rol?.Nombre ?? string.Empty)
            ])
        };

        return new TokenGenerado(new JsonWebTokenHandler().CreateToken(descriptor), expira);
    }
}

/// <summary>Nombres cortos de los claims del token; Program.cs los usa para leer nombre y rol.</summary>
public static class ClaimsJwt
{
    public const string IdUsuario = JwtRegisteredClaimNames.Sub;
    public const string Nombre = JwtRegisteredClaimNames.Name;
    public const string Correo = JwtRegisteredClaimNames.Email;
    public const string Rol = "role";
}
