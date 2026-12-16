using Abstracciones.Modelos.Reportes;

namespace Abstracciones.Interfaces.DA.IReporteDA;

/// <summary>
/// Consultas de los reportes (HU-17). Todas filtran por la fecha de inicio de la reserva (o de la sanción) en el rango
/// [desde, hastaExclusivo); un extremo nulo significa sin límite.
/// </summary>
public interface IReporteDa
{
    /// <summary>Ocupación por recurso. Usa el procedimiento almacenado sp_ReporteOcupacionPorPeriodo.</summary>
    Task<List<OcupacionRecursoFila>> OcupacionPorPeriodo(DateTime? desde, DateTime? hastaExclusivo);

    Task<List<ReservasPorUsuarioFila>> ReservasPorUsuario(DateTime? desde, DateTime? hastaExclusivo);

    Task<List<AusenciasSancionesFila>> AusenciasYSanciones(DateTime? desde, DateTime? hastaExclusivo, DateTime ahora);

    Task<List<RecursoSolicitadoFila>> RecursosMasSolicitados(DateTime? desde, DateTime? hastaExclusivo);
}
