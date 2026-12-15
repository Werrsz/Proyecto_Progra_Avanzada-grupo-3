using Abstracciones.Constantes;
using Abstracciones.DTOs.Reserva;
using Abstracciones.Interfaces.Flujo.IHistorialReservaFlujo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SistemasReserva.API.Controllers;

/// <summary>Historial de una reserva (HU-16, sección 6.2). Solo lectura: la bitácora no se edita ni se borra.</summary>
[ApiController]
[Route("api/reserva")]
[Authorize(Roles = Roles.Administrador)]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public class HistorialReservaController(IHistorialReservaFlujo historialFlujo) : ControllerBase
{
    /// <summary>Bitácora de cambios de estado y decisiones de aprobación de la reserva, ambas en orden cronológico.</summary>
    [HttpGet("{id:int}/historial")]
    [ProducesResponseType<HistorialReservaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<HistorialReservaDto>> Historial(int id) =>
        Ok(await historialFlujo.ObtenerHistorial(id));
}
