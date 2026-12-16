using Abstracciones.Enums;

namespace Abstracciones.Modelos;

/// <summary>
/// Sanción que impide reservar a un usuario durante un período (RN-06 y RN-07). Es un registro: no se borra.
/// Al vencer o levantarse solo cambia Activo; quién la creó y quién la levantó (y cuándo) quedan guardados (HU-15).
/// Todas las fechas se guardan en UTC, igual que la bitácora.
/// </summary>
public class Sancion
{
    public int IdSancion { get; set; }

    /// <summary>Usuario que no puede reservar mientras la sanción esté activa.</summary>
    public int IdSancionado { get; set; }

    /// <summary>Administrador que creó la sanción. Nulo si la creó el Sistema (sanción automática).</summary>
    public int? IdSancionador { get; set; }

    /// <summary>Registro de uso (devolución dañada o incompleta) que originó la sanción manual. Nulo en las automáticas.</summary>
    public int? IdRegistro { get; set; }

    public TipoSancion Tipo { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }

    /// <summary>Verdadero hasta que la sanción vence (tarea en segundo plano) o un administrador la levanta.</summary>
    public bool Activo { get; set; } = true;

    /// <summary>Administrador que la levantó antes de su vencimiento, y cuándo (HU-15).</summary>
    public int? IdUsuarioLevanto { get; set; }
    public DateTime? FechaLevantada { get; set; }

    // Anulables a propósito: EF los carga solo cuando se piden con Include.
    public Usuario? Sancionado { get; set; }
    public Usuario? Sancionador { get; set; }
    public Usuario? UsuarioLevanto { get; set; }
    public RegistroDeUso? Registro { get; set; }
}
