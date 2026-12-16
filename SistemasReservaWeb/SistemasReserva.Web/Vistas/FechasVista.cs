namespace SistemasReserva.Web.Vistas;

/// <summary>
/// El API guarda las fechas de la bitácora y del registro de uso en UTC. Aquí se muestran en hora de Costa Rica.
/// (Las horas de inicio y fin de las reservas son horas locales y se muestran tal cual.)
/// </summary>
public static class FechasVista
{
    private static readonly TimeZoneInfo Zona = BuscarZona();

    public static string FechaHora(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Zona).ToString("dd/MM/yyyy HH:mm");

    private static TimeZoneInfo BuscarZona()
    {
        foreach (var id in new[] { "America/Costa_Rica", "Central America Standard Time" })
        {
            try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
            catch (TimeZoneNotFoundException) { }
            catch (InvalidTimeZoneException) { }
        }

        return TimeZoneInfo.Local;
    }
}
