using Abstracciones.Interfaces.Flujo.IRolFlujo;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Mvc;

namespace SistemasReserva.API.Controllers;

[ApiController]
[Route("api/rol")]
public class RolController : ControllerBase
{
    private readonly IRolFlujo _rolFlujo;

    public RolController(IRolFlujo rolFlujo)
    {
        _rolFlujo = rolFlujo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _rolFlujo.ListarTodos());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var rol = await _rolFlujo.ObtenerRol(id);
            return Ok(rol);
        }
        catch (Exception ex)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Rol no encontrado",
                Detail = ex.Message
            });
        }
    }

    [HttpPost]
    public async Task<IActionResult> CrearRol(Rol rol)
    {
        var response = await _rolFlujo.CrearRol(rol);
        return CreatedAtAction(nameof(GetById), new { id = response.IdRol }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarRol(int id, Rol rol)
    {
        try
        {
            var rolActualizado = await _rolFlujo.ModificarRol(id, rol);
            return Ok(rolActualizado);
        }
        catch (Exception ex)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Rol no encontrado",
                Detail = ex.Message
            });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarRol(int id)
    {
        try
        {
            await _rolFlujo.EliminarRol(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Rol no encontrado",
                Detail = ex.Message
            });
        }
    }
}
