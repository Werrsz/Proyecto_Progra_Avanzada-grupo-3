using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemasReserva.Web.Seguridad;
using SistemasReserva.Web.Servicios;

namespace SistemasReserva.Web.Controllers;

/// <summary>HU-19: calendario semanal de ocupación por recurso activo, alimentado dinámicamente con JsonResult.</summary>
[Authorize(Roles = $"{Roles.Usuario},{Roles.Aprobador},{Roles.Administrador}")]
public class CalendarioController(IApiRecursosCliente recursos) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(int? idRecurso = null)
    {
        var activos = (await recursos.Listar()).Where(r => r.Activo).OrderBy(r => r.Nombre).ToList();
        ViewData["RecursosActivos"] = activos;
        ViewData["IdRecursoSeleccionado"] = idRecurso ?? activos.FirstOrDefault()?.IdRecurso ?? 0;
        return View();
    }

    [HttpGet]
    public async Task<JsonResult> Semana(int idRecurso, DateOnly? fecha = null)
    {
        var datos = await recursos.ObtenerCalendario(idRecurso, fecha);
        return Json(datos);
    }
}
