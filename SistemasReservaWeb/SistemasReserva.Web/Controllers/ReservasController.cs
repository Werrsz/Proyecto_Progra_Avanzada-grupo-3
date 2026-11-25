using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemasReserva.Web.Seguridad;
using SistemasReserva.Web.Servicios;
using SistemasReserva.Web.ViewModels;

namespace SistemasReserva.Web.Controllers;

/// <summary>Nueva reserva y su detalle. Recepción no reserva, por eso no entra aquí (el API también lo rechaza con 403).</summary>
[Authorize(Roles = $"{Roles.Usuario},{Roles.Aprobador},{Roles.Administrador}")]
public class ReservasController(IApiReservasCliente reservas, IApiRecursosCliente recursos) : Controller
{
    // El API valida con los nombres Inicio y Fin; en el formulario esos campos se llaman Desde y Hasta.
    private static readonly Dictionary<string, string> CamposDelFormulario = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Inicio"] = nameof(ReservaFormularioViewModel.Desde),
        ["Fin"] = nameof(ReservaFormularioViewModel.Hasta)
    };

    [HttpGet]
    public async Task<IActionResult> Crear(int idRecurso)
    {
        var modelo = new ReservaFormularioViewModel { IdRecurso = idRecurso };
        modelo.Recurso = await recursos.Obtener(idRecurso);
        return View(modelo);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(ReservaFormularioViewModel modelo)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var creada = await reservas.Crear(new
                {
                    modelo.IdRecurso,
                    Inicio = modelo.Fecha.ToDateTime(modelo.Desde),
                    Fin = modelo.Fecha.ToDateTime(modelo.Hasta),
                    modelo.Asistentes,
                    modelo.Motivo
                });

                // Post-Redirect-Get: al recargar el detalle con F5 no se vuelve a enviar la reserva.
                TempData["Exito"] = creada.Estado == Models.Api.EstadoReserva.Pendiente
                    ? "Reserva registrada. Queda pendiente de aprobación."
                    : "Reserva confirmada.";
                return RedirectToAction(nameof(Detalle), new { id = creada.IdReserva });
            }
            catch (ApiException ex)
            {
                AgregarErroresDelApi(ex);
            }
        }

        modelo.Recurso = await recursos.Obtener(modelo.IdRecurso);
        return View(modelo);
    }

    public async Task<IActionResult> Detalle(int id) => View(await reservas.Obtener(id));

    [HttpPost]
    [Authorize(Roles = Roles.Aprobador)]
    public Task<IActionResult> Aprobar(int id, string? comentario) =>
    Resolver(id, () => reservas.Aprobar(id, comentario), "Reserva aprobada.");

    [HttpPost]
    [Authorize(Roles = Roles.Aprobador)]
    public Task<IActionResult> Rechazar(int id, string? comentario) =>
        Resolver(id, () => reservas.Rechazar(id, comentario), "Reserva rechazada.");

    [HttpPost]
    public Task<IActionResult> Cancelar(int id) =>
        Resolver(id, () => reservas.Cancelar(id), "Reserva cancelada.");

    /// <summary>Ejecuta la acción y vuelve al detalle (Post-Redirect-Get). Si el API rechaza, se muestra su mensaje.</summary>
    private async Task<IActionResult> Resolver(int id, Func<Task<Models.Api.ReservaApi>> accion, string exito)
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

        return RedirectToAction(nameof(Detalle), new { id });
    }

    /// <summary>
    /// 400 de validación: errores por campo. 400 de regla (RN-02, RN-03) y 409 (RN-01): mensaje general del formulario.
    /// </summary>
    private void AgregarErroresDelApi(ApiException ex)
    {
        if (ex.Problema.Errors is { Count: > 0 } errores)
        {
            foreach (var (campo, mensajes) in errores)
                foreach (var mensaje in mensajes)
                    ModelState.AddModelError(CamposDelFormulario.GetValueOrDefault(campo, campo), mensaje);
            return;
        }

        ModelState.AddModelError(string.Empty, ex.Message);
    }
}
