using Abstracciones.Constantes;
using Abstracciones.DTOs.Horario;
using Abstracciones.Interfaces.Flujo.IHorarioRecursoFlujo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SistemasReserva.API.Controllers;

[ApiController]
[Route("api/recurso/{idRecurso:int}/horarios")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
public class HorarioRecursoController(IHorarioRecursoFlujo flujo) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<List<HorarioRespuestaDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<HorarioRespuestaDto>>> Listar(int idRecurso) =>
        Ok(await flujo.ListarPorRecurso(idRecurso));

    [HttpGet("{idHorario:int}")]
    [ProducesResponseType<HorarioRespuestaDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<HorarioRespuestaDto>> Obtener(int idRecurso, int idHorario) =>
        Ok(await flujo.ObtenerHorario(idRecurso, idHorario));

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType<HorarioRespuestaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<HorarioRespuestaDto>> Crear(int idRecurso, HorarioGuardarDto horario)
    {
        var creado = await flujo.CrearHorario(idRecurso, horario);
        return CreatedAtAction(nameof(Obtener), new { idRecurso, idHorario = creado.IdHorario }, creado);
    }

    [HttpPut("{idHorario:int}")]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType<HorarioRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<HorarioRespuestaDto>> Actualizar(int idRecurso, int idHorario, HorarioGuardarDto horario) =>
        Ok(await flujo.ModificarHorario(idRecurso, idHorario, horario));

    [HttpDelete("{idHorario:int}")]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Eliminar(int idRecurso, int idHorario)
    {
        await flujo.EliminarHorario(idRecurso, idHorario);
        return NoContent();
    }
}
