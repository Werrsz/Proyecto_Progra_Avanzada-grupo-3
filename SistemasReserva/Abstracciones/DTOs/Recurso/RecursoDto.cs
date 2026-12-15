using System.ComponentModel.DataAnnotations;
using Abstracciones.DTOs.Bloqueo;
using Abstracciones.DTOs.Horario;
using Abstracciones.Enums;

namespace Abstracciones.DTOs.Recurso;

public class RecursoCrearDto
{
    [Required, MaxLength(20)]
    public string Codigo { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [EnumDataType(typeof(TipoRecurso))]
    public TipoRecurso Tipo { get; set; }

    [Range(1, 1000)]
    public int Capacidad { get; set; }

    [MaxLength(200)]
    public string? Ubicacion { get; set; }

    public bool RequiereAprobacion { get; set; }

    /// <summary>Usuarios con rol Aprobador responsables del recurso (RN-09). Obligatorio si RequiereAprobacion.</summary>
    public List<int> IdAprobadores { get; set; } = [];
}

public class RecursoActualizarDto
{
    [Required, MaxLength(20)]
    public string Codigo { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Nombre { get; set; } = string.Empty;

    [EnumDataType(typeof(TipoRecurso))]
    public TipoRecurso Tipo { get; set; }

    [Range(1, 1000)]
    public int Capacidad { get; set; }

    [MaxLength(200)]
    public string? Ubicacion { get; set; }

    public bool RequiereAprobacion { get; set; }

    public bool Activo { get; set; } = true;

    /// <summary>
    /// RN-09: confirma la desactivación aunque el recurso tenga reservas activas futuras (estas se mantienen).
    /// Solo se evalúa al pasar de activo a inactivo.
    /// </summary>
    public bool ConfirmarDesactivacion { get; set; }
}

public record RecursoRespuestaDto(
    int IdRecurso,
    string Codigo,
    string Nombre,
    TipoRecurso Tipo,
    int Capacidad,
    string? Ubicacion,
    bool RequiereAprobacion,
    bool Activo,
    List<RecursoCaracteristicaRespuestaDto> Caracteristicas,
    List<HorarioRespuestaDto> Horarios,
    List<BloqueoRespuestaDto> Bloqueos,
    List<AprobadorRespuestaDto> Aprobadores);

public class RecursoCaracteristicaAsignarDto
{
    [Range(1, int.MaxValue)]
    public int IdCaracteristica { get; set; }

    [Range(1, 1000)]
    public int Cantidad { get; set; } = 1;
}

public class RecursoCaracteristicaCantidadDto
{
    [Range(1, 1000)]
    public int Cantidad { get; set; } = 1;
}

public record RecursoCaracteristicaRespuestaDto(int IdCaracteristica, string Nombre, int Cantidad);

public class AprobadorAsignarDto
{
    [Range(1, int.MaxValue)]
    public int IdUsuario { get; set; }
}

public record AprobadorRespuestaDto(int IdUsuario, string Nombre, string Correo);

/// <summary>Resultado de consultar si un recurso puede reservarse en un rango (RN-02).</summary>
public record DisponibilidadRespuestaDto(bool Disponible, string? Motivo);
