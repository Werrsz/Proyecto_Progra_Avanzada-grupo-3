using Abstracciones.Constantes;
using Abstracciones.DTOs.Bloqueo;
using Abstracciones.Interfaces.Flujo.IBloqueoFlujo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SistemasReserva.API.Controllers;

[ApiController]
[Route("api/recurso/{idRecurso:int}/bloqueos")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
public class BloqueoController(IBloqueoFlujo flujo) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<List<BloqueoRespuestaDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<BloqueoRespuestaDto>>> Listar(int idRecurso) =>
        Ok(await flujo.ListarPorRecurso(idRecurso));

    [HttpGet("{idBloqueo:int}")]
    [ProducesResponseType<BloqueoRespuestaDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<BloqueoRespuestaDto>> Obtener(int idRecurso, int idBloqueo) =>
        Ok(await flujo.ObtenerBloqueo(idRecurso, idBloqueo));

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType<BloqueoRespuestaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<BloqueoRespuestaDto>> Crear(int idRecurso, BloqueoGuardarDto bloqueo)
    {
        var creado = await flujo.CrearBloqueo(idRecurso, bloqueo);
        return CreatedAtAction(nameof(Obtener), new { idRecurso, idBloqueo = creado.IdBloqueo }, creado);
    }

    [HttpPut("{idBloqueo:int}")]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType<BloqueoRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<BloqueoRespuestaDto>> Actualizar(int idRecurso, int idBloqueo, BloqueoGuardarDto bloqueo) =>
        Ok(await flujo.ModificarBloqueo(idRecurso, idBloqueo, bloqueo));

    [HttpDelete("{idBloqueo:int}")]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Eliminar(int idRecurso, int idBloqueo)
    {
        await flujo.EliminarBloqueo(idRecurso, idBloqueo);
        return NoContent();
    }
}
