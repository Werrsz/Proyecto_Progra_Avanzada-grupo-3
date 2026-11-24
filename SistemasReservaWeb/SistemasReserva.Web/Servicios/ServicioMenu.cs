using System.Security.Claims;
using SistemasReserva.Web.Seguridad;

namespace SistemasReserva.Web.Servicios;

public record ItemMenu(string Texto, string Controlador, string Accion, bool Disponible = true);

public interface IServicioMenu
{
    IReadOnlyList<ItemMenu> ObtenerItems(ClaimsPrincipal usuario);
}

/// <summary>
/// Arma el menú principal según el rol del usuario. Se inyecta en la vista _MenuPrincipal (@inject).
/// Las opciones con Disponible = false corresponden a módulos de otros integrantes que aún no existen.
/// </summary>
public class ServicioMenu : IServicioMenu
{
    private static readonly (ItemMenu Item, string[] Roles)[] Items =
    [
        (new ItemMenu("Recursos", "Recursos", "Index"), [Roles.Administrador, Roles.Aprobador, Roles.Usuario, Roles.Recepcion]),
        (new ItemMenu("Mis reservas", "Reservas", "Index", Disponible: false), [Roles.Usuario, Roles.Aprobador, Roles.Administrador]),
        (new ItemMenu("Aprobaciones", "Aprobaciones", "Index", Disponible: false), [Roles.Aprobador, Roles.Administrador]),
        (new ItemMenu("Recepción", "Recepcion", "Index", Disponible: false), [Roles.Recepcion, Roles.Administrador]),
        (new ItemMenu("Sanciones", "Sanciones", "Index", Disponible: false), [Roles.Administrador]),
        (new ItemMenu("Usuarios", "Usuarios", "Index", Disponible: false), [Roles.Administrador])
    ];

    public IReadOnlyList<ItemMenu> ObtenerItems(ClaimsPrincipal usuario) =>
        Items.Where(i => i.Roles.Any(usuario.IsInRole)).Select(i => i.Item).ToList();
}
