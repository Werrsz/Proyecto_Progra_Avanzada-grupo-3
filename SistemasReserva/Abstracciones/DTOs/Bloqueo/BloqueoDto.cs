using System.ComponentModel.DataAnnotations;
using Abstracciones.Validaciones;

namespace Abstracciones.DTOs.Bloqueo;

[FinPosteriorAInicio(nameof(Inicio), nameof(Fin), ErrorMessage = "El fin del bloqueo debe ser posterior al inicio.")]
public class BloqueoGuardarDto
{
    public DateTime Inicio { get; set; }

    public DateTime Fin { get; set; }

    [Required, MaxLength(250)]
    public string Motivo { get; set; } = string.Empty;
}

public record BloqueoRespuestaDto(int IdBloqueo, int IdRecurso, DateTime Inicio, DateTime Fin, string Motivo);
