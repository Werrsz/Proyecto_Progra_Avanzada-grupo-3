using Abstracciones.Enums;

namespace Abstracciones.Modelos;

public class Reserva
{
    public int IdReserva { get; set; }
    public int IdRecurso { get; set; }
    public int IdUsuarioSolicita { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public int Asistentes { get; set; }
    public string? Motivo { get; set; }
    public EstadoReserva Estado { get; set; }
    public DateTime FechaCreacion { get; set; }

    /// <summary>
    /// Token de concurrencia optimista (rowversion): si dos usuarios cambian la misma reserva, el segundo recibe 409.
    /// SQL Server lo genera solo. NO se inicializa con un arreglo vacío ([]): EF lo trataría como un valor explícito
    /// e intentaría insertarlo, y SQL Server rechaza insertar valores en una columna rowversion.
    /// </summary>
    public byte[] Version { get; set; } = null!;

    // Anulables a propósito: al crear solo se envían los ids; EF los carga cuando se piden con Include.
    public Recurso? Recurso { get; set; }
    public Usuario? Usuario { get; set; }
}
