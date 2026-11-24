using Abstracciones.DTOs.Autenticacion;
using Abstracciones.Interfaces.Flujo.IAutenticacionFlujo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemasReserva.API.Seguridad;

namespace SistemasReserva.API.Controllers;

[ApiController]
[Route("api/autenticacion")]
[Produces("application/json")]
public class AutenticacionController(IAutenticacionFlujo autenticacionFlujo) : ControllerBase
{
    /// <summary>Inicia sesión y devuelve el JWT junto con el nombre y el rol del usuario.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<SesionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<SesionDto>> Login(LoginDto login) =>
        Ok(await autenticacionFlujo.IniciarSesion(login));

    /// <summary>Devuelve los datos del usuario autenticado según su token.</summary>
    [HttpGet("yo")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Yo() => Ok(new
    {
        IdUsuario = int.Parse(User.FindFirst(ClaimsJwt.IdUsuario)!.Value),
        Nombre = User.FindFirst(ClaimsJwt.Nombre)?.Value,
        Correo = User.FindFirst(ClaimsJwt.Correo)?.Value,
        Rol = User.FindFirst(ClaimsJwt.Rol)?.Value
    });
}
