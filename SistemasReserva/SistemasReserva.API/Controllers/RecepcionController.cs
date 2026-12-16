using Abstracciones.Constantes;
using Abstracciones.DTOs.RegistroUso;
using Abstracciones.DTOs.Reserva;
using Abstracciones.Interfaces.Flujo.IRegistroUsoFlujo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemasReserva.API.Seguridad;

namespace SistemasReserva.API.Controllers;

/// <summary>Trabajo de Recepción: entrega y devolución de los recursos reservados (HU-11 y HU-12).</summary>
[ApiController]
[Route("api/recepcion")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public class RecepcionController(IRegistroUsoFlujo registroUsoFlujo) : ControllerBase
{
    private const string RolesQueConsultan = $"{Roles.Recepcion},{Roles.Administrador}";

    /// <summary>Reservas Aprobadas que esperan la entrega, las más próximas primero. Con búsqueda por recurso y paginación.</summary>
    [HttpGet("entregas")]
    [Authorize(Roles = Roles.Recepcion)]
    [ProducesResponseType<PaginaDto<ReservaRespuestaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PaginaDto<ReservaRespuestaDto>>> PendientesDeEntrega([FromQuery] ReservaFiltroDto filtro) =>
        Ok(await registroUsoFlujo.ListarPendientesDeEntrega(filtro));

    /// <summary>Reservas EnUso que esperan la devolución, las más próximas primero. Con búsqueda por recurso y paginación.</summary>
    [HttpGet("devoluciones")]
    [Authorize(Roles = Roles.Recepcion)]
    [ProducesResponseType<PaginaDto<ReservaRespuestaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PaginaDto<ReservaRespuestaDto>>> PendientesDeDevolucion([FromQuery] ReservaFiltroDto filtro) =>
        Ok(await registroUsoFlujo.ListarPendientesDeDevolucion(filtro));

    /// <summary>
    /// Registra la entrega de una reserva Aprobada (HU-11). Solo desde su hora de inicio y hasta la tolerancia configurada
    /// (15 minutos) después; fuera de esa ventana responde 400. La reserva pasa a EnUso.
    /// </summary>
    [HttpPost("reservas/{id:int}/entrega")]
    [Authorize(Roles = Roles.Recepcion)]
    [ProducesResponseType<RegistroUsoRespuestaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegistroUsoRespuestaDto>> RegistrarEntrega(int id)
    {
        var registro = await registroUsoFlujo.RegistrarEntrega(IdUsuarioActual(), id);
        return CreatedAtAction(nameof(ObtenerUso), new { id }, registro);
    }

    /// <summary>
    /// Registra la devolución de una reserva EnUso (HU-12). El estado puede ser Conforme, Danado o Incompleto; los dos últimos
    /// exigen una observación y quedan marcados para revisión. La reserva pasa a Completada.
    /// </summary>
    [HttpPost("reservas/{id:int}/devolucion")]
    [Authorize(Roles = Roles.Recepcion)]
    [ProducesResponseType<RegistroUsoRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegistroUsoRespuestaDto>> RegistrarDevolucion(int id, DevolucionRegistrarDto devolucion) =>
        Ok(await registroUsoFlujo.RegistrarDevolucion(IdUsuarioActual(), id, devolucion));

    /// <summary>Registro de entrega y devolución de una reserva. Lo consulta Recepción o el administrador.</summary>
    [HttpGet("reservas/{id:int}/uso")]
    [Authorize(Roles = RolesQueConsultan)]
    [ProducesResponseType<RegistroUsoRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RegistroUsoRespuestaDto>> ObtenerUso(int id) =>
        Ok(await registroUsoFlujo.ObtenerPorReserva(id));

    // El controlador solo extrae el id del token; las reglas viven en Flujo.
    private int IdUsuarioActual() => int.Parse(User.FindFirst(ClaimsJwt.IdUsuario)!.Value);
}
