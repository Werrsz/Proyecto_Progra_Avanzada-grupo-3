using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemasReserva.Web.Seguridad;
using SistemasReserva.Web.Servicios;
using SistemasReserva.Web.ViewModels;

namespace SistemasReserva.Web.Controllers;

/// <summary>Pantalla de Recepción: entrega y devolución de recursos (HU-11 y HU-12). Las reglas las decide el API.</summary>
[Authorize(Roles = Roles.Recepcion)]
public class RecepcionController(IApiRecepcionCliente recepcion) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? busqueda, int paginaEntregas = 1, int paginaDevoluciones = 1) =>
        View(new RecepcionViewModel
        {
            Entregas = await recepcion.ListarPendientesDeEntrega(busqueda, Math.Max(1, paginaEntregas)),
            Devoluciones = await recepcion.ListarPendientesDeDevolucion(busqueda, Math.Max(1, paginaDevoluciones)),
            Busqueda = busqueda
        });

    [HttpPost]
    public Task<IActionResult> Entrega(int id) =>
        Ejecutar(() => recepcion.RegistrarEntrega(id), $"Entrega de la reserva #{id} registrada.");

    [HttpPost]
    public Task<IActionResult> Devolucion(int id, DevolucionFormularioViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return Task.FromResult<IActionResult>(RedirectToAction(nameof(Index)));
        }

        return Ejecutar(() => recepcion.RegistrarDevolucion(id, modelo.Estado, modelo.Observacion),
            $"Devolución de la reserva #{id} registrada.");
    }

    /// <summary>Post-Redirect-Get: al recargar la lista con F5 no se vuelve a enviar la acción. Si el API rechaza, se muestra su mensaje.</summary>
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
