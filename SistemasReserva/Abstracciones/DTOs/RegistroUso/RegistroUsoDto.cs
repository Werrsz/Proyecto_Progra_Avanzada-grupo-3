using System.ComponentModel.DataAnnotations;
using Abstracciones.Enums;

namespace Abstracciones.DTOs.RegistroUso;

/// <summary>
/// Datos de la devolución. Quién la registra sale del token y la reserva de la ruta, nunca del cuerpo (evita el over-posting).
/// La observación es obligatoria si el estado es Danado o Incompleto: esa regla (HU-12) la aplica Flujo.
/// </summary>
public class DevolucionRegistrarDto
{
    [EnumDataType(typeof(EstadoDevolucion), ErrorMessage = "Estado de devolución no válido.")]
    public EstadoDevolucion Estado { get; set; }

    [MaxLength(500, ErrorMessage = "La observación admite máximo {1} caracteres.")]
    public string? Observacion { get; set; }
}

public record RegistroUsoRespuestaDto(
    int IdRegistro,
    int IdReserva,
    int IdUsuarioRecepcion,
    string UsuarioRecepcion,
    DateTime Entrega,
    DateTime? Devolucion,
    EstadoDevolucion? EstadoDevolucion,
    string? Observacion,
    bool RequiereRevision);
