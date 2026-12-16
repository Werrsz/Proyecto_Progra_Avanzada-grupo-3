using Abstracciones.Constantes;
using Abstracciones.DTOs.Recurso;
using Abstracciones.Interfaces.Flujo.ICalendarioFlujo;
using Abstracciones.Interfaces.Flujo.IRecursoFlujo;
using Abstracciones.Interfaces.Flujo.IValidadores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SistemasReserva.API.Controllers;

[ApiController]
[Route("api/recurso")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public class RecursoController(
    IRecursoFlujo recursoFlujo,
    IValidadorDisponibilidadRecurso validadorDisponibilidad,
    ICalendarioFlujo calendarioFlujo)
    : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<List<RecursoRespuestaDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RecursoRespuestaDto>>> Listar() => Ok(await recursoFlujo.ListarTodos());

    [HttpGet("{id:int}")]
    [ProducesResponseType<RecursoRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RecursoRespuestaDto>> Obtener(int id) => Ok(await recursoFlujo.ObtenerRecurso(id));

    /// <summary>RN-02: indica si el recurso puede reservarse en el rango y para la cantidad de asistentes indicada.</summary>
    [HttpGet("{id:int}/disponibilidad")]
    [ProducesResponseType<DisponibilidadRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DisponibilidadRespuestaDto>> Disponibilidad(
        int id, [FromQuery] DateTime inicio, [FromQuery] DateTime fin, [FromQuery] int asistentes = 1) =>
        Ok(await validadorDisponibilidad.Evaluar(id, inicio, fin, asistentes));

    /// <summary>HU-19: calendario semanal de ocupación del recurso (horarios, reservas activas y bloqueos).</summary>
    [HttpGet("{id:int}/calendario")]
    [ProducesResponseType<CalendarioSemanaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CalendarioSemanaDto>> Calendario(int id, [FromQuery] DateOnly? fecha = null) =>
        Ok(await calendarioFlujo.ObtenerSemana(id, fecha));

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType<RecursoRespuestaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RecursoRespuestaDto>> Crear(RecursoCrearDto recurso)
    {
        var creado = await recursoFlujo.CrearRecurso(recurso);
        return CreatedAtAction(nameof(Obtener), new { id = creado.IdRecurso }, creado);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType<RecursoRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RecursoRespuestaDto>> Actualizar(int id, RecursoActualizarDto recurso) =>
        Ok(await recursoFlujo.ModificarRecurso(id, recurso));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id)
    {
        await recursoFlujo.EliminarRecurso(id);
        return NoContent();
    }
}
