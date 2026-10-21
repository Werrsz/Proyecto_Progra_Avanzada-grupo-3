using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Abstracciones.Modelos;

[Table("Usuarios")]
public class Usuario
{
    [Key]
    public int IdUsuario { get; set; }

    [MaxLength(255)]
    public string? Nombre { get; set; }

    [Required]
    [MaxLength(50)]
    public required string Identificacion { get; set; }

    [Required]
    [MaxLength(255)]
    [EmailAddress]
    public required string Correo { get; set; }

    [Required]
    public required string PasswordHash { get; set; }

    [Required]
    public int IdRol { get; set; }

    [ForeignKey(nameof(IdRol))]
    public Rol Rol { get; set; } = null!;

    public bool Activo { get; set; } = true;
}