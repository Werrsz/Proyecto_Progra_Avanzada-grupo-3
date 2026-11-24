using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemasReserva.Web.Models;
using SistemasReserva.Web.Models.Api;
using SistemasReserva.Web.Servicios;
using SistemasReserva.Web.ViewModels;

namespace SistemasReserva.Web.Controllers;

[Authorize]
public class HomeController(IApiRecursosCliente api) : Controller
{
    public async Task<IActionResult> Index()
    {
        var recursos = await api.Listar();
        var ahora = DateTime.Now;

        return View(new InicioViewModel
        {
            TotalRecursos = recursos.Count,
            Activos = recursos.Count(r => r.Activo),
            ConAprobacion = recursos.Count(r => r.RequiereAprobacion),
            CapacidadTotal = recursos.Where(r => r.Activo).Sum(r => r.Capacidad),
            PorTipo = Enum.GetValues<TipoRecurso>()
                .Select(t => (t, recursos.Count(r => r.Tipo == t)))
                .ToList(),
            ProximosBloqueos = recursos
                .SelectMany(r => r.Bloqueos.Where(b => b.Fin >= ahora).Select(b => (r, b)))
                .OrderBy(x => x.b.Inicio)
                .Take(5)
                .ToList()
        });
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
