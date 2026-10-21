using Abstracciones.Interfaces.Flujo.IUsuarioFlujo;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Mvc;

namespace SistemasReserva.API.Controllers;

[ApiController]
[Route("api/usuario")]
public class UsuarioController : ControllerBase
{
    private readonly IUsuarioFlujo _usuarioFlujo;

    public UsuarioController(IUsuarioFlujo usuarioFlujo)
    {
        _usuarioFlujo = usuarioFlujo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _usuarioFlujo.ListarTodos());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var usuario = await _usuarioFlujo.ObtenerUsuario(id);
            return Ok(usuario);
        }
        catch (Exception ex)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Usuario no encontrado",
                Detail = ex.Message
            });
        }
    }

    [HttpPost]
    public async Task<IActionResult> CrearUsuario(Usuario usuario)
    {
        var response = await _usuarioFlujo.CrearUsuario(usuario);
        return CreatedAtAction(nameof(GetById), new { id = response.IdUsuario }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarUsuario(int id, Usuario usuario)
    {
        try
        {
            var usuarioActualizado = await _usuarioFlujo.ModificarUsuario(id, usuario);
            return Ok(usuarioActualizado);
        }
        catch (Exception ex)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Usuario no encontrado",
                Detail = ex.Message
            });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarUsuario(int id)
    {
        try
        {
            await _usuarioFlujo.EliminarUsuario(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Usuario no encontrado",
                Detail = ex.Message
            });
        }
    }

}