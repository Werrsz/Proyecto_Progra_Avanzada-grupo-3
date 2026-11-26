using System.ComponentModel.DataAnnotations;
using Abstracciones.Enums;

namespace Abstracciones.DTOs.Reserva;

/// <summary>Filtros de las listas de reservas: estado, búsqueda por recurso, orden y paginación.</summary>
public class ReservaFiltroDto
{
    public EstadoReserva? Estado { get; set; }

    [MaxLength(100)]
    public string? Buscar { get; set; }

    /// <summary>"fecha_asc" o "fecha_desc" (por defecto).</summary>
    public string? Orden { get; set; }

    [Range(1, int.MaxValue)]
    public int Pagina { get; set; } = 1;

    [Range(1, 50)]
    public int Tamano { get; set; } = 10;
}

public record PaginaDto<T>(List<T> Elementos, int Total, int Pagina, int Tamano)
{
    public int TotalPaginas => Tamano <= 0 ? 0 : (int)Math.Ceiling(Total / (double)Tamano);
}