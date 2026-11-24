using Abstracciones.Constantes;
using Abstracciones.DTOs.Caracteristica;
using Abstracciones.Interfaces.Flujo.ICaracteristicaFlujo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SistemasReserva.API.Controllers;

[ApiController]
[Route("api/caracteristica")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public class CaracteristicaController(ICaracteristicaFlujo caracteristicaFlujo) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<List<CaracteristicaRespuestaDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CaracteristicaRespuestaDto>>> Listar() => Ok(await caracteristicaFlujo.ListarTodas());

    [HttpGet("{id:int}")]
    [ProducesResponseType<CaracteristicaRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CaracteristicaRespuestaDto>> Obtener(int id) =>
        Ok(await caracteristicaFlujo.ObtenerCaracteristica(id));

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType<CaracteristicaRespuestaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CaracteristicaRespuestaDto>> Crear(CaracteristicaGuardarDto caracteristica)
    {
        var creada = await caracteristicaFlujo.CrearCaracteristica(caracteristica);
        return CreatedAtAction(nameof(Obtener), new { id = creada.IdCaracteristica }, creada);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType<CaracteristicaRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CaracteristicaRespuestaDto>> Actualizar(int id, CaracteristicaGuardarDto caracteristica) =>
        Ok(await caracteristicaFlujo.ModificarCaracteristica(id, caracteristica));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Eliminar(int id)
    {
        await caracteristicaFlujo.EliminarCaracteristica(id);
        return NoContent();
    }
}
