using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemasReserva.Web.Models.Api;
using SistemasReserva.Web.Seguridad;
using SistemasReserva.Web.Servicios;
using SistemasReserva.Web.ViewModels;

namespace SistemasReserva.Web.Controllers;

/// <summary>Pantalla de sanciones del administrador (HU-14 y HU-15): consulta, sanción manual y levantamiento. Las reglas las decide el API.</summary>
[Authorize(Roles = Roles.Administrador)]
public class SancionesController(IApiSancionesCliente sanciones) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(EstadoSancion? estado, int pagina = 1) =>
        View(new SancionesViewModel
        {
            Sanciones = await sanciones.Listar(estado, Math.Max(1, pagina)),
            RegistrosParaRevision = await sanciones.ListarRegistrosParaRevision(),
            Estado = estado
        });

    [HttpPost]
    public async Task<IActionResult> Crear(SancionManualFormularioViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return RedirectToAction(nameof(Index));
        }

        return await Ejecutar(() => sanciones.CrearManual(modelo.IdRegistro, modelo.Motivo, modelo.DuracionDias),
            "Sanción registrada.");
    }

    [HttpPost]
    public Task<IActionResult> Levantar(int id) =>
        Ejecutar(() => sanciones.Levantar(id), $"Sanción #{id} levantada.");

    /// <summary>Post-Redirect-Get: al recargar con F5 no se repite la acción. Si el API rechaza, se muestra su mensaje.</summary>
    private async Task<IActionResult> Ejecutar(Func<Task> accion, string exito)
    {
        try
        {
            await accion();
            TempData["Exito"] = exito;
        }
        catch (ApiException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
