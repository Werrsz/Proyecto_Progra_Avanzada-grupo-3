using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemasReserva.Web.Models.Api;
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
        var riesgos = new Dictionary<int, RiesgoNoShowApi>();
        foreach (var r in resultado.Elementos)
            riesgos[r.IdReserva] = await reservas.ObtenerRiesgoNoShow(r.IdReserva);

        ViewData["Riesgos"] = riesgos;
        return View(new AprobacionesViewModel { Resultado = resultado, Busqueda = busqueda });
    }
}
