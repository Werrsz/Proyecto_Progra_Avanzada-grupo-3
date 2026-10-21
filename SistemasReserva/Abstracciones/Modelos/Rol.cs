using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Abstracciones.Modelos;

[Table("Rol")]
public class Rol
{
    [Key]
    public int IdRol { get; set; }
    [Required]
    public required string Nombre { get; set; }
}