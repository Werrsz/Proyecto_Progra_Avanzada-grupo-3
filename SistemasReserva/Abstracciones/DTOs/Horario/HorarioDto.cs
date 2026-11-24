using System.ComponentModel.DataAnnotations;
using Abstracciones.Validaciones;

namespace Abstracciones.DTOs.Horario;

[FinPosteriorAInicio(nameof(HoraApertura), nameof(HoraCierre), ErrorMessage = "La hora de cierre debe ser posterior a la de apertura.")]
public class HorarioGuardarDto
{
    [EnumDataType(typeof(DayOfWeek))]
    public DayOfWeek DiaSemana { get; set; }

    public TimeOnly HoraApertura { get; set; }

    public TimeOnly HoraCierre { get; set; }
}

public record HorarioRespuestaDto(int IdHorario, int IdRecurso, DayOfWeek DiaSemana, TimeOnly HoraApertura, TimeOnly HoraCierre);
