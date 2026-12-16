using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemasReserva.Web.Models.Api;
using SistemasReserva.Web.Seguridad;
using SistemasReserva.Web.Servicios;
using SistemasReserva.Web.ViewModels;

namespace SistemasReserva.Web.Controllers;

/// <summary>Reporte de bitácora (HU-16, sección 6.2): al indicar el número de una reserva muestra su historial completo.</summary>
[Authorize(Roles = Roles.Administrador)]
public class BitacoraController(IApiReservasCliente reservas, IApiHistorialCliente historial) : Controller
{
    // Es una consulta, por eso usa GET: el resultado se puede recargar y compartir.
    [HttpGet]
    public async Task<IActionResult> Index(int? id)
    {
        if (id is null or < 1) return View(new BitacoraConsultaViewModel());

        try
        {
            var reserva = await reservas.Obtener(id.Value);
            var detalle = await DetalleReservaConstructor.Armar(historial, reserva);
            return View(new BitacoraConsultaViewModel { IdReserva = id, Detalle = detalle });
        }
        catch (ApiException ex) when (ex.Problema.Status == StatusCodes.Status404NotFound)
        {
            ModelState.AddModelError(nameof(id), $"No existe la reserva {id}.");
            return View(new BitacoraConsultaViewModel { IdReserva = id });
        }
    }
}
