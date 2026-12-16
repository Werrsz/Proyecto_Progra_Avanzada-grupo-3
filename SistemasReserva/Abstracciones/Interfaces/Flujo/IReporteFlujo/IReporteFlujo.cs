using Abstracciones.DTOs.Reporte;

namespace Abstracciones.Interfaces.Flujo.IReporteFlujo;

/// <summary>
/// Reportes CSV del administrador (HU-17). Cada uno se genera en UTF-8 con BOM (abre bien en Excel), con encabezados aunque
/// no haya datos. 400 (regla HU-17) si el rango de fechas es inválido.
/// </summary>
public interface IReporteFlujo
{
    Task<ArchivoCsv> OcupacionPorPeriodo(ReporteFiltroDto filtro);
    Task<ArchivoCsv> ReservasPorUsuario(ReporteFiltroDto filtro);
    Task<ArchivoCsv> AusenciasYSanciones(ReporteFiltroDto filtro);
    Task<ArchivoCsv> RecursosMasSolicitados(ReporteFiltroDto filtro);
}
