namespace SistemasReserva.Web.ViewModels;

public record ReporteDisponible(string Clave, string Titulo, string Descripcion);

public class ReportesViewModel
{
    public DateOnly? Desde { get; init; }
    public DateOnly? Hasta { get; init; }

    public static readonly IReadOnlyList<ReporteDisponible> Reportes =
    [
        new("ocupacion", "Ocupación por período", "Reservas, ausencias y horas reservadas de cada recurso."),
        new("reservas-por-usuario", "Reservas por usuario", "Total de reservas de cada usuario según su estado."),
        new("ausencias-sanciones", "Ausencias y sanciones", "Ausencias (NoShow) y sanciones automáticas y manuales por usuario."),
        new("recursos-mas-solicitados", "Recursos más solicitados", "Recursos ordenados de más a menos solicitados.")
    ];
}
