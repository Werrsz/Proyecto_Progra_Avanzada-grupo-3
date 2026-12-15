using SistemasReserva.Web.Models.Api;

namespace SistemasReserva.Web.ViewModels;

/// <summary>Detalle de una reserva. El historial y el registro de uso solo se cargan para el administrador (HU-16).</summary>
public class ReservaDetalleViewModel
{
    public required ReservaApi Reserva { get; init; }
    public HistorialReservaApi? Historial { get; init; }
    public RegistroUsoApi? Uso { get; init; }

    /// <summary>Si el historial no se pudo cargar, el motivo para mostrarlo en lugar de romper la página.</summary>
    public string? ErrorHistorial { get; init; }
}

/// <summary>Consulta de la bitácora por número de reserva (reporte de la sección 6.2).</summary>
public class BitacoraConsultaViewModel
{
    public int? IdReserva { get; init; }
    public ReservaDetalleViewModel? Detalle { get; init; }
}
