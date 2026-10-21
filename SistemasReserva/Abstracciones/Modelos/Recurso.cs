using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Abstracciones.Modelos;

[Table("Recurso")]
public class Recurso
{
    [Key]
    public int IdRecurso { get; set; }
    [Required]
    public required string Codigo { get; set; }
    [Required]
    public required string Nombre { get; set; }
    [Required]
    public required  string Tipo { get; set; }
    [Required]
    public required int Capacidad { get; set; }
    public string? Ubicacion { get; set; }
    public bool RequiereAprobacion { get; set; } = true;
    public bool Activo { get; set; } = true;
}