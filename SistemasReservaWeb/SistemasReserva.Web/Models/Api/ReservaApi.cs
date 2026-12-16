namespace SistemasReserva.Web.Models.Api;

// Copias de los contratos JSON de reservas. La MVC no referencia los proyectos del API: solo conoce su HTTP.

public enum EstadoReserva
{
    Pendiente,
    Aprobada,
    Rechazada,
    Cancelada,
    EnUso,
    Completada,
    NoShow
}

public record ReservaApi(
    int IdReserva,
    int IdRecurso,
    string RecursoCodigo,
    string RecursoNombre,
    int IdUsuarioSolicita,
    string UsuarioNombre,
    DateTime Inicio,
    DateTime Fin,
    int Asistentes,
    string? Motivo,
    EstadoReserva Estado,
    DateTime FechaCreacion,
    string Version);

public record RiesgoNoShowApi(
    int IdReserva,
    int? Porcentaje,
    string Etiqueta,
    bool TieneDatosSuficientes);
