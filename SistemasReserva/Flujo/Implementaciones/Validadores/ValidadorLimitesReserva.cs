using System.Globalization;
using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IReservaDA;
using Abstracciones.Interfaces.Flujo.IValidadores;
using Abstracciones.Opciones;

namespace Flujo.Implementaciones.Validadores;

/// <summary>
/// RN-03: límite de reservas activas por usuario y por semana, y duración máxima según el tipo de recurso.
/// Los dos parámetros salen de ReservasOpciones (configuración), no del código (RG-03).
/// </summary>
public class ValidadorLimitesReserva(IReservaDa reservaDa, ReservasOpciones opciones) : IValidadorLimitesReserva
{
    public const string CodigoRegla = "RN-03";

    public async Task Validar(int idUsuario, TipoRecurso tipo, DateTime inicio, DateTime fin)
    {
        var maxHoras = opciones.ObtenerDuracionMaxima(tipo);
        if ((fin - inicio).TotalHours > maxHoras)
            throw new ReglaNegocioException(CodigoRegla,
                $"La duración máxima para este tipo de recurso es de {maxHoras.ToString("0.##", CultureInfo.InvariantCulture)} horas.");

        // Cuentan las reservas activas de la semana (lunes a domingo) en la que cae la nueva reserva.
        var lunes = InicioDeSemana(inicio);
        var activas = await reservaDa.ContarActivas(idUsuario, lunes, lunes.AddDays(7));
        if (activas >= opciones.MaxActivasPorSemana)
            throw new ReglaNegocioException(CodigoRegla,
                $"Alcanzó el máximo de {opciones.MaxActivasPorSemana} reservas activas por semana.");
    }

    /// <summary>Lunes a las 00:00 de la semana de la fecha dada (la semana va de lunes a domingo).</summary>
    public static DateTime InicioDeSemana(DateTime fecha)
    {
        var diasDesdeLunes = ((int)fecha.DayOfWeek + 6) % 7;
        return fecha.Date.AddDays(-diasDesdeLunes);
    }
}
