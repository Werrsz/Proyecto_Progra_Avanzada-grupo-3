using Microsoft.AspNetCore.Mvc.Rendering;
using SistemasReserva.Web.Models.Api;

namespace SistemasReserva.Web.ViewModels;

public class MisReservasViewModel
{
    public required PaginaApi<ReservaApi> Resultado { get; init; }
    public EstadoReserva? Estado { get; init; }
    public string? Busqueda { get; init; }
    public string Orden { get; init; } = "fecha_desc";

    public static readonly SelectListItem[] OpcionesOrden =
    [
        new("Más recientes primero", "fecha_desc"),
        new("Más antiguas primero", "fecha_asc")
    ];
}

public class AprobacionesViewModel
{
    public required PaginaApi<ReservaApi> Resultado { get; init; }
    public string? Busqueda { get; init; }
}