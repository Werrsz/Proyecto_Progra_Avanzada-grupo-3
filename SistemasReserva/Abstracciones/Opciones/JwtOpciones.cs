using System.ComponentModel.DataAnnotations;

namespace Abstracciones.Opciones;

/// <summary>Parámetros del token JWT (patrón Options). La Clave vive en user-secrets o variables de entorno.</summary>
public class JwtOpciones
{
    public const string Seccion = "Jwt";

    [Required] public string Emisor { get; set; } = string.Empty;
    [Required] public string Audiencia { get; set; } = string.Empty;
    [Required, MinLength(32)] public string Clave { get; set; } = string.Empty;
    [Range(1, 1440)] public int MinutosExpiracion { get; set; } = 120;
}
