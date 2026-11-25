using System.ComponentModel.DataAnnotations;
using Abstracciones.Enums;

namespace Abstracciones.Opciones;

/// <summary>Parámetros configurables de las reglas de reserva (RN-03 y RG-03). Sección "Reservas" de appsettings.</summary>
public class ReservasOpciones
{
    public const string Seccion = "Reservas";

    /// <summary>Máximo de reservas activas (Pendiente, Aprobada o EnUso) por usuario y por semana de lunes a domingo.</summary>
    [Range(1, 100)]
    public int MaxActivasPorSemana { get; set; } = 5;

    /// <summary>Duración máxima de una reserva, en horas, según el tipo de recurso.</summary>
    public Dictionary<TipoRecurso, double> DuracionMaximaHoras { get; set; } = new()
    {
        [TipoRecurso.Sala] = 4,
        [TipoRecurso.Laboratorio] = 3,
        [TipoRecurso.EquipoAudiovisual] = 8
    };

    private const double DuracionPorDefecto = 4;

    public double ObtenerDuracionMaxima(TipoRecurso tipo) =>
        DuracionMaximaHoras.TryGetValue(tipo, out var horas) ? horas : DuracionPorDefecto;
}
