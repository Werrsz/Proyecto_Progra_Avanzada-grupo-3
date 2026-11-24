using Abstracciones.Constantes;
using Abstracciones.DTOs.Recurso;
using Abstracciones.Interfaces.Flujo.IRecursoAprobadorFlujo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SistemasReserva.API.Controllers;

/// <summary>Aprobadores responsables de un recurso (RN-09).</summary>
[ApiController]
[Route("api/recurso/{idRecurso:int}/aprobadores")]
[Authorize(Roles = Roles.Administrador)]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
public class RecursoAprobadorController(IRecursoAprobadorFlujo flujo) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<List<AprobadorRespuestaDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AprobadorRespuestaDto>>> Listar(int idRecurso) =>
        Ok(await flujo.ListarPorRecurso(idRecurso));

    [HttpPost]
    [ProducesResponseType<AprobadorRespuestaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AprobadorRespuestaDto>> Asignar(int idRecurso, AprobadorAsignarDto asignacion)
    {
        var asignado = await flujo.Asignar(idRecurso, asignacion);
        return CreatedAtAction(nameof(Listar), new { idRecurso }, asignado);
    }

    [HttpDelete("{idUsuario:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Quitar(int idRecurso, int idUsuario)
    {
        await flujo.Quitar(idRecurso, idUsuario);
        return NoContent();
    }
}
