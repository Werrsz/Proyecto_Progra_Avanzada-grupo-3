using System.Globalization;

namespace Flujo.Mapeos;

/// <summary>Formatos para los mensajes de negocio, independientes de la cultura del servidor.</summary>
public static class Formatos
{
    private static readonly string[] Dias = ["domingo", "lunes", "martes", "miércoles", "jueves", "viernes", "sábado"];

    public static string Dia(DayOfWeek dia) => Dias[(int)dia];

    public static string FechaHora(DateTime fecha) => fecha.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

    public static string Hora(TimeOnly hora) => hora.ToString("HH:mm", CultureInfo.InvariantCulture);
}
