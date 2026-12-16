using System.ComponentModel.DataAnnotations;
using Abstracciones.Enums;

namespace Abstracciones.DTOs.Sancion;

/// <summary>
/// Datos de una sanción manual (HU-15). El administrador sale del token y el usuario sancionado se deduce del registro de uso
/// (el solicitante de la reserva), así que no se reciben en el cuerpo (evita el over-posting).
/// </summary>
public class SancionCrearDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione el registro de uso que origina la sanción.")]
    public int IdRegistro { get; set; }

    [Required(ErrorMessage = "El motivo es obligatorio."), MaxLength(500, ErrorMessage = "El motivo admite máximo {1} caracteres.")]
    public string Motivo { get; set; } = string.Empty;

    [Range(1, 365, ErrorMessage = "La duración debe estar entre {1} y {2} días.")]
    public int DuracionDias { get; set; }
}

/// <summary>Filtro de la lista de sanciones: estado y paginación.</summary>
public class SancionFiltroDto
{
    public EstadoSancion? Estado { get; set; }

    [Range(1, int.MaxValue)]
    public int Pagina { get; set; } = 1;

    [Range(1, 50)]
    public int Tamano { get; set; } = 10;
}

public record SancionRespuestaDto(
    int IdSancion,
    int IdSancionado,
    string Sancionado,
    string CorreoSancionado,
    TipoSancion Tipo,
    string Motivo,
    DateTime FechaInicio,
    DateTime FechaFin,
    EstadoSancion Estado,
    int? IdRegistro,
    int? IdSancionador,
    string Sancionador,
    int? IdUsuarioLevanto,
    string? UsuarioLevanto,
    DateTime? FechaLevantada);

/// <summary>Devolución dañada o incompleta que espera revisión del administrador y todavía no tiene sanción.</summary>
public record RegistroRevisionRespuestaDto(
    int IdRegistro,
    int IdReserva,
    int IdUsuario,
    string Usuario,
    string Recurso,
    EstadoDevolucion? EstadoDevolucion,
    string? Observacion,
    DateTime? Devolucion);
