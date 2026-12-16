using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemasReserva.Web.Seguridad;
using SistemasReserva.Web.Servicios;
using SistemasReserva.Web.ViewModels;

namespace SistemasReserva.Web.Controllers;

/// <summary>Descarga de reportes CSV del administrador (HU-17). El API genera el archivo; aquí se entrega al navegador con FileResult.</summary>
[Authorize(Roles = Roles.Administrador)]
public class ReportesController(IApiReportesCliente reportes) : Controller
{
    [HttpGet]
    public IActionResult Index(DateOnly? desde, DateOnly? hasta) =>
        View(new ReportesViewModel { Desde = desde, Hasta = hasta });

    // Es una consulta de solo lectura, por eso usa GET (un enlace de descarga).
    [HttpGet]
    public async Task<IActionResult> Descargar(string reporte, DateOnly? desde, DateOnly? hasta)
    {
        // Solo se aceptan los reportes de la lista: el nombre viaja a la ruta del API.
        if (ReportesViewModel.Reportes.All(r => r.Clave != reporte))
            return NotFound();

        try
        {
            var archivo = await reportes.Descargar(reporte, desde, hasta);
            return File(archivo.Contenido, "text/csv; charset=utf-8", archivo.Nombre);
        }
        catch (ApiException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index), new { desde, hasta });
        }
    }
}
