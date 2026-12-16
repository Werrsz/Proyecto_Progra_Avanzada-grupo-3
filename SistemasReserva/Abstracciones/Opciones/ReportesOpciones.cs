using System.ComponentModel.DataAnnotations;

namespace Abstracciones.Opciones;

/// <summary>Parámetros de los reportes CSV (HU-17). Sección "Reportes" de appsettings.</summary>
public class ReportesOpciones
{
    public const string Seccion = "Reportes";

    /// <summary>
    /// Separador de columnas. Por defecto punto y coma: es el separador de lista de Excel en español (Costa Rica),
    /// que usa la coma como separador decimal. Con "," el archivo se abre en una sola columna en ese Excel.
    /// </summary>
    [Required, StringLength(1, MinimumLength = 1)]
    public string Separador { get; set; } = ";";
}
