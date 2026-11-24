using Abstracciones.Constantes;
using Abstracciones.DTOs.Recurso;
using Abstracciones.Interfaces.Flujo.IRecursoCaracteristicaFlujo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SistemasReserva.API.Controllers;

/// <summary>Características asignadas a un recurso (tabla intermedia con cantidad).</summary>
[ApiController]
[Route("api/recurso/{idRecurso:int}/caracteristicas")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
public class RecursoCaracteristicaController(IRecursoCaracteristicaFlujo flujo) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<List<RecursoCaracteristicaRespuestaDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RecursoCaracteristicaRespuestaDto>>> Listar(int idRecurso) =>
        Ok(await flujo.ListarPorRecurso(idRecurso));

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType<RecursoCaracteristicaRespuestaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RecursoCaracteristicaRespuestaDto>> Asignar(int idRecurso, RecursoCaracteristicaAsignarDto asignacion)
    {
        var asignada = await flujo.Asignar(idRecurso, asignacion);
        return CreatedAtAction(nameof(Listar), new { idRecurso }, asignada);
    }

    [HttpPut("{idCaracteristica:int}")]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType<RecursoCaracteristicaRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<RecursoCaracteristicaRespuestaDto>> ModificarCantidad(
        int idRecurso, int idCaracteristica, RecursoCaracteristicaCantidadDto cantidad) =>
        Ok(await flujo.ModificarCantidad(idRecurso, idCaracteristica, cantidad));

    [HttpDelete("{idCaracteristica:int}")]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Quitar(int idRecurso, int idCaracteristica)
    {
        await flujo.Quitar(idRecurso, idCaracteristica);
        return NoContent();
    }
}
