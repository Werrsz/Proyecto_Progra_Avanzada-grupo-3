namespace SistemasReserva.Web.Models.Api;

// Copias de los contratos JSON de Recepción e historial. La MVC no referencia los proyectos del API: solo conoce su HTTP.

public enum EstadoDevolucion
{
    Conforme,
    Danado,
    Incompleto
}

public record RegistroUsoApi(
    int IdRegistro,
    int IdReserva,
    int IdUsuarioRecepcion,
    string UsuarioRecepcion,
    DateTime Entrega,
    DateTime? Devolucion,
    EstadoDevolucion? EstadoDevolucion,
    string? Observacion,
    bool RequiereRevision);

public record BitacoraApi(
    int IdBitacora,
    int IdReserva,
    int? IdUsuario,
    string Usuario,
    EstadoReserva? EstadoAnterior,
    EstadoReserva EstadoNuevo,
    string? Comentario,
    DateTime Fecha);

public record AprobacionApi(
    int IdAprobacion,
    int IdReserva,
    int IdAprobador,
    string Aprobador,
    bool Aprobada,
    string? Comentario,
    DateTime Fecha);

public record HistorialReservaApi(int IdReserva, List<BitacoraApi> Bitacora, List<AprobacionApi> Aprobaciones);
