namespace SistemasReserva.Web.Seguridad;

/// <summary>Mismos nombres de rol que usa el API en el claim "role" del JWT.</summary>
public static class Roles
{
    public const string Administrador = "Administrador";
    public const string Aprobador = "Aprobador";
    public const string Usuario = "Usuario";
    public const string Recepcion = "Recepcion";
}
