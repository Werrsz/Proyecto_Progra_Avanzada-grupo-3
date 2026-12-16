using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemasReserva.Web.Models.Api;
using SistemasReserva.Web.Seguridad;
using SistemasReserva.Web.Servicios;
using SistemasReserva.Web.ViewModels;

namespace SistemasReserva.Web.Controllers;

/// <summary>Mis reservas, nueva reserva y su detalle. Recepción no reserva, por eso no entra aquí (el API también lo rechaza con 403).</summary>
[Authorize(Roles = $"{Roles.Usuario},{Roles.Aprobador},{Roles.Administrador}")]
public class ReservasController(
    IApiReservasCliente reservas,
    IApiRecursosCliente recursos,
    IApiHistorialCliente historial) : Controller
{
    // El API valida con los nombres Inicio y Fin; en el formulario esos campos se llaman Desde y Hasta.
    private static readonly Dictionary<string, string> CamposDelFormulario = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Inicio"] = nameof(ReservaFormularioViewModel.Desde),
        ["Fin"] = nameof(ReservaFormularioViewModel.Hasta)
    };

    [HttpGet]
    public async Task<IActionResult> Index(EstadoReserva? estado, string? busqueda, string orden = "fecha_desc", int pagina = 1)
    {
        var resultado = await reservas.ListarMias(estado, busqueda, orden, Math.Max(1, pagina));

        return View(new MisReservasViewModel
        {
            Resultado = resultado,
            Estado = estado,
            Busqueda = busqueda,
            Orden = orden
        });
    }

    [HttpGet]
    public async Task<IActionResult> Crear(int idRecurso, DateOnly? fecha = null, TimeOnly? desde = null, TimeOnly? hasta = null)
    {
        var recurso = await ObtenerRecursoONulo(idRecurso);
        if (recurso is null) return NotFound();

        var modelo = new ReservaFormularioViewModel { IdRecurso = idRecurso, Recurso = recurso };
        if (fecha is { } f) modelo.Fecha = f;
        if (desde is { } d) modelo.Desde = d;
        if (hasta is { } h) modelo.Hasta = h;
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
                TempData["Exito"] = creada.Estado == EstadoReserva.Pendiente
                    ? "Reserva registrada. Queda pendiente de aprobación."
                    : "Reserva confirmada.";
                return RedirectToAction(nameof(Detalle), new { id = creada.IdReserva });
            }
            catch (ApiException ex)
            {
                AgregarErroresDelApi(ex);
            }
        }

        modelo.Recurso = await ObtenerRecursoONulo(modelo.IdRecurso);
        return View(modelo);
    }

    public async Task<IActionResult> Detalle(int id)
    {
        try
        {
            var reserva = await reservas.Obtener(id);

            if (User.IsInRole(Roles.Aprobador) || User.IsInRole(Roles.Administrador))
                ViewData["RiesgoNoShow"] = await reservas.ObtenerRiesgoNoShow(id);

            // HU-16: el administrador ve además la bitácora, las aprobaciones y el registro de entrega/devolución.
            return View(User.IsInRole(Roles.Administrador)
                ? await DetalleReservaConstructor.Armar(historial, reserva)
                : new ReservaDetalleViewModel { Reserva = reserva });
        }
        catch (ApiException ex) when (ex.Problema.Status == StatusCodes.Status404NotFound)
        {
            return NotFound();
        }
        catch (ApiException ex) when (ex.Problema.Status == StatusCodes.Status403Forbidden)
        {
            // Una reserva de otro usuario: el API responde 403 y aquí se muestra la página de acceso denegado.
            return Forbid();
        }
    }

    [HttpPost]
    [Authorize(Roles = Roles.Aprobador)]
    public Task<IActionResult> Aprobar(int id, string? comentario, bool desdeLista = false) =>
        Resolver(id, () => reservas.Aprobar(id, comentario), "Reserva aprobada.", desdeLista ? "Aprobaciones" : null);

    [HttpPost]
    [Authorize(Roles = Roles.Aprobador)]
    public Task<IActionResult> Rechazar(int id, string? comentario, bool desdeLista = false) =>
        Resolver(id, () => reservas.Rechazar(id, comentario), "Reserva rechazada.", desdeLista ? "Aprobaciones" : null);

    [HttpPost]
    public Task<IActionResult> Cancelar(int id, bool desdeLista = false) =>
        Resolver(id, () => reservas.Cancelar(id), "Reserva cancelada.", desdeLista ? "Reservas" : null);

    /// <summary>Ejecuta la acción y vuelve a la lista (si venía de ahí) o al detalle (Post-Redirect-Get). Si el API rechaza, se muestra su mensaje.</summary>
    private async Task<IActionResult> Resolver(int id, Func<Task<ReservaApi>> accion, string exito, string? volverALista)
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

        return volverALista is null
            ? RedirectToAction(nameof(Detalle), new { id })
            : RedirectToAction("Index", volverALista);
    }

    private async Task<RecursoApi?> ObtenerRecursoONulo(int idRecurso)
    {
        try
        {
            return await recursos.Obtener(idRecurso);
        }
        catch (ApiException ex) when (ex.Problema.Status == StatusCodes.Status404NotFound)
        {
            return null;
        }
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