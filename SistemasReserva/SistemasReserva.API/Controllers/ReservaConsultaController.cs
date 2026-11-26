using Abstracciones.Constantes;
using Abstracciones.DTOs.Reserva;
using Abstracciones.Interfaces.Flujo.IReservaConsultaFlujo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemasReserva.API.Seguridad;

namespace SistemasReserva.API.Controllers;

[ApiController]
[Route("api/reserva")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public class ReservaConsultaController(IReservaConsultaFlujo consultaFlujo) : ControllerBase
{
    private const string RolesQueReservan = $"{Roles.Usuario},{Roles.Aprobador},{Roles.Administrador}";

    /// <summary>Mis reservas, con filtro por estado, búsqueda por recurso, orden por fecha y paginación.</summary>
    [HttpGet("mias")]
    [Authorize(Roles = RolesQueReservan)]
    [ProducesResponseType<PaginaDto<ReservaRespuestaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PaginaDto<ReservaRespuestaDto>>> Mias([FromQuery] ReservaFiltroDto filtro) =>
        Ok(await consultaFlujo.ListarMias(IdUsuarioActual(), filtro));

    /// <summary>Bandeja del aprobador: reservas Pendientes de sus recursos, sin las propias.</summary>
    [HttpGet("pendientes")]
    [Authorize(Roles = Roles.Aprobador)]
    [ProducesResponseType<PaginaDto<ReservaRespuestaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PaginaDto<ReservaRespuestaDto>>> Pendientes([FromQuery] ReservaFiltroDto filtro) =>
        Ok(await consultaFlujo.ListarPendientesParaAprobar(IdUsuarioActual(), filtro));

    private int IdUsuarioActual() => int.Parse(User.FindFirst(ClaimsJwt.IdUsuario)!.Value);
}