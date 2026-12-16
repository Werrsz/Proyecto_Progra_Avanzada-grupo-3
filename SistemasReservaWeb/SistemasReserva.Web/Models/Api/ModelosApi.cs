using System.Text.Json;

namespace SistemasReserva.Web.Models.Api;

// Copias de los contratos JSON del API. La MVC no referencia los proyectos del API: solo conoce su HTTP.

public enum TipoRecurso
{
    Sala,
    Laboratorio,
    EquipoAudiovisual
}

public record SesionApi(string Token, DateTime ExpiraUtc, int IdUsuario, string Nombre, string Correo, string Rol);

public record RecursoApi(
    int IdRecurso,
    string Codigo,
    string Nombre,
    TipoRecurso Tipo,
    int Capacidad,
    string? Ubicacion,
    bool RequiereAprobacion,
    bool Activo,
    List<RecursoCaracteristicaApi> Caracteristicas,
    List<HorarioApi> Horarios,
    List<BloqueoApi> Bloqueos,
    List<AprobadorApi> Aprobadores);

public record RecursoCaracteristicaApi(int IdCaracteristica, string Nombre, int Cantidad);

public record CaracteristicaApi(int IdCaracteristica, string Nombre);

public record HorarioApi(int IdHorario, int IdRecurso, DayOfWeek DiaSemana, TimeOnly HoraApertura, TimeOnly HoraCierre);

public record BloqueoApi(int IdBloqueo, int IdRecurso, DateTime Inicio, DateTime Fin, string Motivo);

public record AprobadorApi(int IdUsuario, string Nombre, string Correo);

public record UsuarioApi(int IdUsuario, string Nombre, string Correo, string? Rol, bool Activo);

public record DisponibilidadApi(bool Disponible, string? Motivo);

/// <summary>ProblemDetails / ValidationProblemDetails devuelto por el API.</summary>
public class ProblemaApi
{
    public string? Title { get; set; }
    public string? Detail { get; set; }
    public int? Status { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }

    // RN-09: el API pide confirmar la desactivación de un recurso con reservas activas futuras.
    public bool? RequiereConfirmacion { get; set; }
    public int? ReservasAfectadas { get; set; }

    public static ProblemaApi Desde(string json, int estado)
    {
        try
        {
            return JsonSerializer.Deserialize<ProblemaApi>(json, ApiJson.Opciones) ?? new ProblemaApi { Status = estado };
        }
        catch (JsonException)
        {
            return new ProblemaApi { Status = estado, Title = "Error al comunicarse con el API." };
        }
    }
}

public record HorarioDiaApi(DayOfWeek Dia, TimeOnly Apertura, TimeOnly Cierre);

public record BloqueCalendarioApi(DateTime Inicio, DateTime Fin, string Tipo, string Titulo, string? Estado);

public record CalendarioSemanaApi(
    int IdRecurso,
    string Codigo,
    string Nombre,
    DateOnly Lunes,
    DateOnly Domingo,
    List<HorarioDiaApi> Horarios,
    List<BloqueCalendarioApi> Ocupados);
