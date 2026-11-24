
namespace DA.Configuraciones;

/// <summary>Identificadores fijos de los datos semilla, compartidos entre configuraciones.</summary>
internal static class DatosSemilla
{
    public const int IdRolAdministrador = 1;
    public const int IdRolAprobador = 2;
    public const int IdRolUsuario = 3;
    public const int IdRolRecepcion = 4;

    public const int IdUsuarioAdministrador = 1;
    public const int IdUsuarioAprobador = 2;
    public const int IdUsuarioUsuario = 3;
    public const int IdUsuarioRecepcion = 4;

    // Hash de PasswordHasher (Identity v3) de la contraseña de prueba "Reservas#2026", documentada en el README.
    public const string HashContrasenaPrueba =
        "AQAAAAIAAYagAAAAECx17gXzcVQZMarp3eitqyUlcv1iWODG5GlssZaULFf9sGebON8hxLb6suI+z62Q5Q==";

    public static readonly (int Id, string Nombre)[] Roles =
    [
        (IdRolAdministrador, Abstracciones.Constantes.Roles.Administrador),
        (IdRolAprobador, Abstracciones.Constantes.Roles.Aprobador),
        (IdRolUsuario, Abstracciones.Constantes.Roles.Usuario),
        (IdRolRecepcion, Abstracciones.Constantes.Roles.Recepcion)
    ];

    /// <summary>Recursos que requieren aprobación (tienen al Aprobador semilla como responsable, RN-09).</summary>
    public static readonly int[] RecursosConAprobacion = [3, 4, 7];

    public const int CantidadRecursos = 8;
}
