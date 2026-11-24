using Abstracciones.Interfaces.Servicios;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Identity;

namespace SistemasReserva.API.Seguridad;

/// <summary>Implementa IHasherContrasena con PasswordHasher de ASP.NET Core Identity (PBKDF2 con sal).</summary>
public class HasherContrasena : IHasherContrasena
{
    private readonly PasswordHasher<Usuario> _hasher = new();

    // PasswordHasher no usa el usuario para calcular el hash; se pasa una instancia vacía.
    private static readonly Usuario UsuarioVacio = new();

    public string Hashear(string contrasena) => _hasher.HashPassword(UsuarioVacio, contrasena);

    public bool Verificar(string hash, string contrasena) =>
        _hasher.VerifyHashedPassword(UsuarioVacio, hash, contrasena) != PasswordVerificationResult.Failed;
}
