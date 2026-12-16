using System.ComponentModel.DataAnnotations;

namespace Abstracciones.Opciones;

/// <summary>Parámetros de las sanciones automáticas (RN-06, HU-14 y RG-03). Sección "Sanciones" de appsettings.</summary>
public class SancionesOpciones
{
    public const string Seccion = "Sanciones";

    /// <summary>N: ausencias (NoShow) que generan una sanción automática.</summary>
    [Range(1, 100)]
    public int AusenciasParaSancion { get; set; } = 3;

    /// <summary>D: días hacia atrás en los que se cuentan las ausencias.</summary>
    [Range(1, 365)]
    public int VentanaDias { get; set; } = 30;

    /// <summary>X: días que dura la sanción automática.</summary>
    [Range(1, 365)]
    public int DiasSancion { get; set; } = 7;
}
