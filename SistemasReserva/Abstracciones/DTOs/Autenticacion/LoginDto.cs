using System.ComponentModel.DataAnnotations;

namespace Abstracciones.DTOs.Autenticacion;

public class LoginDto
{
    [Required, EmailAddress, MaxLength(255)]
    public string Correo { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Contrasena { get; set; } = string.Empty;
}
