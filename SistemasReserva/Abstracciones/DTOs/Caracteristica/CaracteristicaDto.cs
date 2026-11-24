using System.ComponentModel.DataAnnotations;

namespace Abstracciones.DTOs.Caracteristica;

public class CaracteristicaGuardarDto
{
    [Required, MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;
}

public record CaracteristicaRespuestaDto(int IdCaracteristica, string Nombre);
