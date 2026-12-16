using Abstracciones.Enums;

namespace Abstracciones.Modelos;

/// <summary>
/// Registro de la entrega y la devolución de una reserva (HU-11 y HU-12). Hay uno por reserva: se crea al
/// entregar el recurso y se completa al devolverlo. Es un registro: no se borra.
/// </summary>
public class RegistroDeUso
{
    public int IdRegistro { get; set; }
    public int IdReserva { get; set; }

    /// <summary>Persona de Recepción que registró la entrega.</summary>
    public int IdUsuarioRecepcion { get; set; }

    public DateTime Entrega { get; set; }

    // Nulos mientras el recurso no se ha devuelto.
    public DateTime? Devolucion { get; set; }
    public EstadoDevolucion? EstadoDevolucion { get; set; }
    public string? Observacion { get; set; }

    /// <summary>Verdadero si la devolución fue Dañada o Incompleta: queda marcada para que el administrador la revise (HU-12, RN-07).</summary>
    public bool RequiereRevision { get; set; }

    // Anulables a propósito: EF los carga solo cuando se piden con Include.
    public Reserva? Reserva { get; set; }
    public Usuario? UsuarioRecepcion { get; set; }
}
