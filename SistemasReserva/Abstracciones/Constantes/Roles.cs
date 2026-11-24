namespace Abstracciones.Constantes;

/// <summary>
/// Nombres de los roles del sistema. Se usan en [Authorize(Roles = ...)] y en las reglas de negocio,
/// así que deben coincidir con los datos semilla de la tabla Roles.
/// </summary>
public static class Roles
{
    public const string Administrador = "Administrador";
    public const string Aprobador = "Aprobador";
    public const string Usuario = "Usuario";
    public const string Recepcion = "Recepcion";
}
