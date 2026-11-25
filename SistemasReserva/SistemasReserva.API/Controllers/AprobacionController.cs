using Abstracciones.Constantes;
using Abstracciones.DTOs.Reserva;
using Abstracciones.Interfaces.Flujo.IAprobacionFlujo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemasReserva.API.Seguridad;

namespace SistemasReserva.API.Controllers;

[ApiController]
[Route("api/reserva")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public class AprobacionController(IAprobacionFlujo aprobacionFlujo) : ControllerBase
{
    private const string RolesQueCancelan = $"{Roles.Usuario},{Roles.Aprobador},{Roles.Administrador}";

    /// <summary>Aprueba una reserva Pendiente. Un aprobador no puede aprobar su propia reserva (RN-04).</summary>
    [HttpPost("{id:int}/aprobar")]
    [Authorize(Roles = Roles.Aprobador)]
    [ProducesResponseType<ReservaRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReservaRespuestaDto>> Aprobar(int id, [FromBody] ReservaDecisionDto? decision) =>
        Ok(await aprobacionFlujo.Aprobar(IdUsuarioActual(), id, decision?.Comentario));

    /// <summary>Rechaza una reserva Pendiente. El comentario es obligatorio.</summary>
    [HttpPost("{id:int}/rechazar")]
    [Authorize(Roles = Roles.Aprobador)]
    [ProducesResponseType<ReservaRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReservaRespuestaDto>> Rechazar(int id, [FromBody] ReservaDecisionDto? decision) =>
        Ok(await aprobacionFlujo.Rechazar(IdUsuarioActual(), id, decision?.Comentario));

    /// <summary>El dueño cancela su reserva Pendiente o Aprobada, hasta antes del inicio.</summary>
    [HttpPost("{id:int}/cancelar")]
    [Authorize(Roles = RolesQueCancelan)]
    [ProducesResponseType<ReservaRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReservaRespuestaDto>> Cancelar(int id) =>
        Ok(await aprobacionFlujo.Cancelar(IdUsuarioActual(), id));

    private int IdUsuarioActual() => int.Parse(User.FindFirst(ClaimsJwt.IdUsuario)!.Value);
}