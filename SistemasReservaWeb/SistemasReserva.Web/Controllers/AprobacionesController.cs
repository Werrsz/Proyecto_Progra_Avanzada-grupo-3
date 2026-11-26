using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemasReserva.Web.Seguridad;
using SistemasReserva.Web.Servicios;
using SistemasReserva.Web.ViewModels;

namespace SistemasReserva.Web.Controllers;

/// <summary>Bandeja del aprobador: reservas Pendientes de los recursos que administra.</summary>
[Authorize(Roles = Roles.Aprobador)]
public class AprobacionesController(IApiReservasCliente reservas) : Controller
{
    public async Task<IActionResult> Index(string? busqueda, int pagina = 1)
    {
        var resultado = await reservas.ListarPendientes(busqueda, Math.Max(1, pagina));

        return View(new AprobacionesViewModel { Resultado = resultado, Busqueda = busqueda });
    }
}
