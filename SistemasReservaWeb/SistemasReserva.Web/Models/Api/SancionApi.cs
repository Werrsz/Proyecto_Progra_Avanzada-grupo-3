namespace SistemasReserva.Web.Models.Api;

// Copias de los contratos JSON de sanciones y reportes. La MVC no referencia los proyectos del API: solo conoce su HTTP.

public enum EstadoSancion
{
    Activa,
    Vencida,
    Levantada
}

public enum TipoSancion
{
    Automatica,
    Manual
}

public record SancionApi(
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

public record RegistroRevisionApi(
    int IdRegistro,
    int IdReserva,
    int IdUsuario,
    string Usuario,
    string Recurso,
    EstadoDevolucion? EstadoDevolucion,
    string? Observacion,
    DateTime? Devolucion);

/// <summary>Archivo descargado del API (un reporte CSV): nombre sugerido y contenido.</summary>
public record ArchivoApi(string Nombre, byte[] Contenido);
