using Abstracciones.DTOs.Reporte;
using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IReporteDA;
using Abstracciones.Interfaces.Flujo.IReporteFlujo;
using Abstracciones.Opciones;
using Flujo.Reportes;

namespace Flujo.Implementaciones.ReporteFlujo;

/// <summary>
/// Reportes CSV del administrador (HU-17): ocupación por período, reservas por usuario, ausencias y sanciones, y recursos más
/// solicitados. Valida el rango, pide los datos al DA y los convierte a CSV; no conoce HTTP ni Entity Framework.
/// </summary>
public class ReporteFlujo(IReporteDa reporteDa, ReportesOpciones opciones, TimeProvider reloj) : IReporteFlujo
{
    public const string CodigoRegla = "HU-17";

    private char Separador => opciones.Separador[0];

    public async Task<ArchivoCsv> OcupacionPorPeriodo(ReporteFiltroDto filtro)
    {
        var (desde, hasta) = Rango(filtro);
        var filas = await reporteDa.OcupacionPorPeriodo(desde, hasta);

        return Archivo("ocupacion",
            ["Código", "Recurso", "Tipo", "Reservas", "Completadas", "Ausencias (NoShow)", "Horas reservadas"],
            filas.Select(f => (IReadOnlyList<object?>)[f.Codigo, f.Nombre, TextoTipo(f.Tipo), f.TotalReservas, f.Completadas, f.NoShow, f.HorasReservadas]));
    }

    public async Task<ArchivoCsv> ReservasPorUsuario(ReporteFiltroDto filtro)
    {
        var (desde, hasta) = Rango(filtro);
        var filas = await reporteDa.ReservasPorUsuario(desde, hasta);

        return Archivo("reservas-por-usuario",
            ["Usuario", "Correo", "Total de reservas", "Completadas", "Canceladas", "Rechazadas", "Ausencias (NoShow)"],
            filas.Select(f => (IReadOnlyList<object?>)[f.Usuario, f.Correo, f.Total, f.Completadas, f.Canceladas, f.Rechazadas, f.NoShow]));
    }

    public async Task<ArchivoCsv> AusenciasYSanciones(ReporteFiltroDto filtro)
    {
        var (desde, hasta) = Rango(filtro);
        var filas = await reporteDa.AusenciasYSanciones(desde, hasta, reloj.GetUtcNow().UtcDateTime);

        return Archivo("ausencias-y-sanciones",
            ["Usuario", "Correo", "Ausencias (NoShow)", "Sanciones automáticas", "Sanciones manuales", "Sanción activa"],
            filas.Select(f => (IReadOnlyList<object?>)[f.Usuario, f.Correo, f.Ausencias, f.SancionesAutomaticas, f.SancionesManuales, f.SancionActiva]));
    }

    public async Task<ArchivoCsv> RecursosMasSolicitados(ReporteFiltroDto filtro)
    {
        var (desde, hasta) = Rango(filtro);
        var filas = await reporteDa.RecursosMasSolicitados(desde, hasta);

        return Archivo("recursos-mas-solicitados",
            ["Código", "Recurso", "Tipo", "Solicitudes", "Horas solicitadas"],
            filas.Select(f => (IReadOnlyList<object?>)[f.Codigo, f.Nombre, TextoTipo(f.Tipo), f.TotalSolicitudes, f.HorasSolicitadas]));
    }

    /// <summary>
    /// HU-17.2: filtro por rango de fechas. Los dos extremos son opcionales e inclusivos; internamente "hasta" es el inicio del
    /// día siguiente (exclusivo), así una reserva del último día del rango sí entra.
    /// </summary>
    private static (DateTime? Desde, DateTime? HastaExclusivo) Rango(ReporteFiltroDto filtro)
    {
        if (filtro.Desde is { } d && filtro.Hasta is { } h && d > h)
            throw new ReglaNegocioException(CodigoRegla, "La fecha inicial no puede ser posterior a la fecha final.");

        var desde = filtro.Desde?.ToDateTime(TimeOnly.MinValue);
        var hasta = filtro.Hasta is { } fin && fin < DateOnly.MaxValue
            ? fin.AddDays(1).ToDateTime(TimeOnly.MinValue)
            : (DateTime?)null;

        return (desde, hasta);
    }

    private ArchivoCsv Archivo(string nombre, string[] encabezados, IEnumerable<IReadOnlyList<object?>> filas)
    {
        var fecha = reloj.GetLocalNow().ToString("yyyyMMdd");
        return new ArchivoCsv($"reporte-{nombre}-{fecha}.csv", GeneradorCsv.Generar(Separador, encabezados, filas));
    }

    private static string TextoTipo(string tipo) =>
        Enum.TryParse<TipoRecurso>(tipo, out var valor) ? TextoTipo(valor) : tipo;

    private static string TextoTipo(TipoRecurso tipo) => tipo switch
    {
        TipoRecurso.EquipoAudiovisual => "Equipo audiovisual",
        _ => tipo.ToString()
    };
}
