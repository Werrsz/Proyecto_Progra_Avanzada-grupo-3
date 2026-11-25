using Abstracciones.Constantes;
using Abstracciones.DTOs.Reserva;
using Abstracciones.Interfaces.Flujo.IReservaFlujo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemasReserva.API.Seguridad;

namespace SistemasReserva.API.Controllers;

[ApiController]
[Route("api/reserva")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public class ReservaController(IReservaFlujo reservaFlujo) : ControllerBase
{
    // Recepción no reserva: solo registra entregas y devoluciones.
    private const string RolesQueReservan = $"{Roles.Usuario},{Roles.Aprobador},{Roles.Administrador}";

    /// <summary>Crea una reserva para el usuario autenticado. Aplica RN-02, RN-03 y RN-01 y la registra en la bitácora.</summary>
    [HttpPost]
    [Authorize(Roles = RolesQueReservan)]
    [ProducesResponseType<ReservaRespuestaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReservaRespuestaDto>> Crear(ReservaCrearDto reserva)
    {
        var creada = await reservaFlujo.CrearReserva(IdUsuarioActual(), reserva);
        return CreatedAtAction(nameof(Obtener), new { id = creada.IdReserva }, creada);
    }

    /// <summary>Un Usuario solo ve sus propias reservas; Administrador, Aprobador y Recepción ven cualquiera.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ReservaRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReservaRespuestaDto>> Obtener(int id) =>
        Ok(await reservaFlujo.ObtenerReserva(IdUsuarioActual(), PuedeVerTodas(), id));

    /// <summary>Historial completo de la reserva en orden cronológico. La bitácora no se puede editar ni borrar.</summary>
    [HttpGet("{id:int}/bitacora")]
    [Authorize(Roles = Roles.Administrador)]
    [ProducesResponseType<List<BitacoraRespuestaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<BitacoraRespuestaDto>>> Bitacora(int id) =>
        Ok(await reservaFlujo.ObtenerBitacora(id));

    // El controlador solo extrae datos del token; la decisión de qué puede ver cada uno vive en Flujo.
    private int IdUsuarioActual() => int.Parse(User.FindFirst(ClaimsJwt.IdUsuario)!.Value);

    private bool PuedeVerTodas() =>
        User.IsInRole(Roles.Administrador) || User.IsInRole(Roles.Aprobador) || User.IsInRole(Roles.Recepcion);
}
