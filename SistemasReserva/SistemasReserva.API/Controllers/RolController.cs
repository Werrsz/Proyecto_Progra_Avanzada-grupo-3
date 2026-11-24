using Abstracciones.Constantes;
using Abstracciones.DTOs.Rol;
using Abstracciones.Interfaces.Flujo.IRolFlujo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SistemasReserva.API.Controllers;

[ApiController]
[Route("api/rol")]
[Authorize(Roles = Roles.Administrador)]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public class RolController(IRolFlujo rolFlujo) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<List<RolRespuestaDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RolRespuestaDto>>> Listar() => Ok(await rolFlujo.ListarTodos());

    [HttpGet("{id:int}")]
    [ProducesResponseType<RolRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RolRespuestaDto>> Obtener(int id) => Ok(await rolFlujo.ObtenerRol(id));

    [HttpPost]
    [ProducesResponseType<RolRespuestaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RolRespuestaDto>> Crear(RolGuardarDto rol)
    {
        var creado = await rolFlujo.CrearRol(rol);
        return CreatedAtAction(nameof(Obtener), new { id = creado.IdRol }, creado);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<RolRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RolRespuestaDto>> Actualizar(int id, RolGuardarDto rol) =>
        Ok(await rolFlujo.ModificarRol(id, rol));

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Eliminar(int id)
    {
        await rolFlujo.EliminarRol(id);
        return NoContent();
    }
}
