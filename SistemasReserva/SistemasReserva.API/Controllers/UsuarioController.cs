using Abstracciones.Constantes;
using Abstracciones.DTOs.Usuario;
using Abstracciones.Interfaces.Flujo.IUsuarioFlujo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SistemasReserva.API.Controllers;

[ApiController]
[Route("api/usuario")]
[Authorize(Roles = Roles.Administrador)]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public class UsuarioController(IUsuarioFlujo usuarioFlujo) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<List<UsuarioRespuestaDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<UsuarioRespuestaDto>>> Listar() => Ok(await usuarioFlujo.ListarTodos());

    [HttpGet("{id:int}")]
    [ProducesResponseType<UsuarioRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UsuarioRespuestaDto>> Obtener(int id) => Ok(await usuarioFlujo.ObtenerUsuario(id));

    [HttpPost]
    [ProducesResponseType<UsuarioRespuestaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioRespuestaDto>> Crear(UsuarioCrearDto usuario)
    {
        var creado = await usuarioFlujo.CrearUsuario(usuario);
        return CreatedAtAction(nameof(Obtener), new { id = creado.IdUsuario }, creado);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<UsuarioRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UsuarioRespuestaDto>> Actualizar(int id, UsuarioActualizarDto usuario) =>
        Ok(await usuarioFlujo.ModificarUsuario(id, usuario));

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id)
    {
        await usuarioFlujo.EliminarUsuario(id);
        return NoContent();
    }
}
