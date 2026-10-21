using Abstracciones.Interfaces.Flujo.IRecursoFlujo;
using Abstracciones.Modelos;
using Microsoft.AspNetCore.Mvc;

namespace SistemasReserva.API.Controllers;

[ApiController]
[Route("api/recurso")]
public class RecursoController : ControllerBase
{
    private readonly IRecursoFlujo _recursoFlujo;

    public RecursoController(IRecursoFlujo recursoFlujo)
    {
        _recursoFlujo = recursoFlujo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _recursoFlujo.ListarTodos());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var recurso = await _recursoFlujo.ObtenerRecurso(id);
            return Ok(recurso);
        }
        catch (Exception ex)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Recurso no encontrado",
                Detail = ex.Message
            });
        }
    }

    [HttpPost]
    public async Task<IActionResult> CrearRecurso(Recurso recurso)
    {
        var response = await _recursoFlujo.CrearRecurso(recurso);
        return CreatedAtAction(nameof(GetById), new { id = response.IdRecurso }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarRecurso(int id, Recurso recurso)
    {
        try
        {
            var recursoActualizado = await _recursoFlujo.ModificarRecurso(id, recurso);
            return Ok(recursoActualizado);
        }
        catch (Exception ex)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Recurso no encontrado",
                Detail = ex.Message
            });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarRecurso(int id)
    {
        try
        {
            await _recursoFlujo.EliminarRecurso(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Recurso no encontrado",
                Detail = ex.Message
            });
        }
    }
}
