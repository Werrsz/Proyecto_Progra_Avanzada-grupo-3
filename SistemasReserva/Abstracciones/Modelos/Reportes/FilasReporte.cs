using Abstracciones.Enums;

namespace Abstracciones.Modelos.Reportes;

/// <summary>
/// Fila del reporte de ocupación. Es el resultado del procedimiento almacenado sp_ReporteOcupacionPorPeriodo: una entidad
/// sin llave (keyless) que no se guarda en ninguna tabla y solo sirve para leer lo que devuelve FromSql.
/// </summary>
public class OcupacionRecursoFila
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public int TotalReservas { get; set; }
    public int Completadas { get; set; }
    public int NoShow { get; set; }
    public decimal HorasReservadas { get; set; }
}

public record ReservasPorUsuarioFila(
    string Usuario, string Correo, int Total, int Completadas, int Canceladas, int Rechazadas, int NoShow);

public record AusenciasSancionesFila(
    string Usuario, string Correo, int Ausencias, int SancionesAutomaticas, int SancionesManuales, bool SancionActiva);

public record RecursoSolicitadoFila(
    string Codigo, string Nombre, TipoRecurso Tipo, int TotalSolicitudes, double HorasSolicitadas);
