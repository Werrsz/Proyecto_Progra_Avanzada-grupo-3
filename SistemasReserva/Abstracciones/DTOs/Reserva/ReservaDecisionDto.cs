using System.ComponentModel.DataAnnotations;

namespace Abstracciones.DTOs.Reserva;

/// <summary>Comentario de una decisión sobre una reserva. El usuario sale del token, nunca del cuerpo.</summary>
public class ReservaDecisionDto
{
    [MaxLength(500)]
    public string? Comentario { get; set; }
}