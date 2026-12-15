using System.ComponentModel.DataAnnotations;

namespace Abstracciones.Opciones;

/// <summary>
/// Parámetros de la entrega en Recepción (RN-05, HU-11 y RG-03). Sección "Recepcion" de appsettings.
/// Los usa tanto el registro de la entrega como la tarea que marca NoShow, para que ambos coincidan.
/// </summary>
public class RecepcionOpciones
{
    public const string Seccion = "Recepcion";

    /// <summary>Minutos después del inicio hasta los que se puede registrar la entrega. Pasado ese plazo la reserva es NoShow.</summary>
    [Range(1, 240)]
    public int MinutosTolerancia { get; set; } = 15;
}
