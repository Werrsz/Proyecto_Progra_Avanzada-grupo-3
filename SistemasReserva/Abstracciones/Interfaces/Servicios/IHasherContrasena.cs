namespace Abstracciones.Interfaces.Servicios;

/// <summary>
/// Abstrae el hash de contraseñas para que Flujo no dependa de Microsoft.AspNetCore.Identity.
/// La implementación (PasswordHasher) vive en el API.
/// </summary>
public interface IHasherContrasena
{
    string Hashear(string contrasena);
    bool Verificar(string hash, string contrasena);
}
