using Abstracciones.Constantes;
using Abstracciones.DTOs.Reserva;
using Abstracciones.DTOs.Sancion;
using Abstracciones.Interfaces.Flujo.ISancionFlujo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemasReserva.API.Http;
using SistemasReserva.API.Seguridad;

namespace SistemasReserva.API.Controllers;

/// <summary>Sanciones (RN-06 y RN-07, HU-14 y HU-15). Solo el administrador las consulta, las crea y las levanta.</summary>
[ApiController]
[Route("api/sancion")]
[Authorize(Roles = Roles.Administrador)]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public class SancionController(ISancionFlujo sancionFlujo) : ControllerBase
{
    /// <summary>
    /// Sanciones con filtro por estado (Activa, Vencida, Levantada) y paginación. Responde con ETag (304 si no cambió) y las
    /// cabeceras X-Total-Count, X-Page, X-Page-Size y X-Total-Pages.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<PaginaDto<SancionRespuestaDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status304NotModified)]
    public async Task<ActionResult> Listar([FromQuery] SancionFiltroDto filtro) =>
        this.OkPaginado(await sancionFlujo.Listar(filtro));

    [HttpGet("{id:int}", Name = nameof(Obtener))]
    [ProducesResponseType<SancionRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status304NotModified)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Obtener(int id) => this.OkConEtag(await sancionFlujo.Obtener(id));

    /// <summary>Devoluciones Dañadas o Incompletas que esperan revisión y todavía no tienen sanción (origen de la sanción manual).</summary>
    [HttpGet("registros-para-revision")]
    [ProducesResponseType<List<RegistroRevisionRespuestaDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RegistroRevisionRespuestaDto>>> RegistrosParaRevision() =>
        Ok(await sancionFlujo.ListarRegistrosParaRevision());

    /// <summary>Sanción manual por una devolución Dañada o Incompleta (HU-15). Queda ligada al registro y guarda quién la creó.</summary>
    [HttpPost]
    [ProducesResponseType<SancionRespuestaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SancionRespuestaDto>> Crear(SancionCrearDto sancion)
    {
        var creada = await sancionFlujo.CrearManual(IdUsuarioActual(), sancion);
        return CreatedAtRoute(nameof(Obtener), new { id = creada.IdSancion }, creada);
    }

    /// <summary>Levanta una sanción activa antes de su vencimiento. Queda registrado quién y cuándo (HU-15). 409 si ya no está activa.</summary>
    [HttpPost("{id:int}/levantar")]
    [ProducesResponseType<SancionRespuestaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SancionRespuestaDto>> Levantar(int id) =>
        Ok(await sancionFlujo.Levantar(IdUsuarioActual(), id));

    // El controlador solo extrae el id del token; las reglas viven en Flujo.
    private int IdUsuarioActual() => int.Parse(User.FindFirst(ClaimsJwt.IdUsuario)!.Value);
}
