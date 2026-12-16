namespace Abstracciones.DTOs.Reporte;

/// <summary>Rango de fechas de los reportes (HU-17). Ambos extremos son opcionales e inclusivos; sin rango se incluye todo.</summary>
public class ReporteFiltroDto
{
    public DateOnly? Desde { get; set; }
    public DateOnly? Hasta { get; set; }
}

/// <summary>Reporte ya generado: nombre sugerido del archivo y su contenido (CSV en UTF-8 con BOM).</summary>
public record ArchivoCsv(string NombreArchivo, byte[] Contenido);
