using System.ComponentModel.DataAnnotations;

namespace Abstracciones.DTOs.Rol;

public class RolGuardarDto
{
    [Required, MaxLength(50)]
    public string Nombre { get; set; } = string.Empty;
}

public record RolRespuestaDto(int IdRol, string Nombre);
