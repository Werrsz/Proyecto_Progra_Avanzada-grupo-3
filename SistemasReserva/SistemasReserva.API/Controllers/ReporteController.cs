using Abstracciones.Constantes;
using Abstracciones.DTOs.Reporte;
using Abstracciones.Interfaces.Flujo.IReporteFlujo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SistemasReserva.API.Controllers;

/// <summary>
/// Reportes CSV del administrador (HU-17). Cada uno se descarga como archivo (text/csv, UTF-8 con BOM) y se puede filtrar
/// por rango de fechas con ?desde=2026-12-01&amp;hasta=2026-12-31. Sin datos, el archivo trae solo los encabezados.
/// </summary>
[ApiController]
[Route("api/reporte")]
[Authorize(Roles = Roles.Administrador)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public class ReporteController(IReporteFlujo reporteFlujo) : ControllerBase
{
    private const string TipoCsv = "text/csv; charset=utf-8";

    /// <summary>Ocupación por recurso en el período (usa el procedimiento almacenado sp_ReporteOcupacionPorPeriodo).</summary>
    [HttpGet("ocupacion")]
    [Produces("text/csv")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Ocupacion([FromQuery] ReporteFiltroDto filtro) =>
        Descargar(await reporteFlujo.OcupacionPorPeriodo(filtro));

    /// <summary>Reservas de cada usuario por estado.</summary>
    [HttpGet("reservas-por-usuario")]
    [Produces("text/csv")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ReservasPorUsuario([FromQuery] ReporteFiltroDto filtro) =>
        Descargar(await reporteFlujo.ReservasPorUsuario(filtro));

    /// <summary>Ausencias (NoShow) y sanciones de cada usuario.</summary>
    [HttpGet("ausencias-sanciones")]
    [Produces("text/csv")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AusenciasYSanciones([FromQuery] ReporteFiltroDto filtro) =>
        Descargar(await reporteFlujo.AusenciasYSanciones(filtro));

    /// <summary>Recursos ordenados de más a menos solicitados.</summary>
    [HttpGet("recursos-mas-solicitados")]
    [Produces("text/csv")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RecursosMasSolicitados([FromQuery] ReporteFiltroDto filtro) =>
        Descargar(await reporteFlujo.RecursosMasSolicitados(filtro));

    // El contenido ya incluye el BOM; File() solo agrega Content-Disposition con el nombre del archivo.
    private FileContentResult Descargar(ArchivoCsv archivo) => File(archivo.Contenido, TipoCsv, archivo.NombreArchivo);
}
