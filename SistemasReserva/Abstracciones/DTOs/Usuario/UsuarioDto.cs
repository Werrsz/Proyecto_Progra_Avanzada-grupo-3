using System.ComponentModel.DataAnnotations;

namespace Abstracciones.DTOs.Usuario;

public class UsuarioCrearDto
{
    [Required, MaxLength(255)]
    public string Nombre { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Identificacion { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(255)]
    public string Correo { get; set; } = string.Empty;

    [Required, MinLength(8), MaxLength(100)]
    public string Contrasena { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int IdRol { get; set; }
}

public class UsuarioActualizarDto
{
    [Required, MaxLength(255)]
    public string Nombre { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Identificacion { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(255)]
    public string Correo { get; set; } = string.Empty;

    /// <summary>Opcional: solo se cambia la contraseña si se envía.</summary>
    [MinLength(8), MaxLength(100)]
    public string? Contrasena { get; set; }

    [Range(1, int.MaxValue)]
    public int IdRol { get; set; }

    public bool Activo { get; set; } = true;
}

/// <summary>Nunca expone el hash de la contraseña.</summary>
public record UsuarioRespuestaDto(int IdUsuario, string Nombre, string Identificacion, string Correo, int IdRol, string? Rol, bool Activo);
