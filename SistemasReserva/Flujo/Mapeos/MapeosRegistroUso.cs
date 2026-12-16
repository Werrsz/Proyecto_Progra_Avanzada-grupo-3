using Abstracciones.DTOs.RegistroUso;
using Abstracciones.DTOs.Reserva;
using Abstracciones.Modelos;

namespace Flujo.Mapeos;

/// <summary>Conversión del registro de uso y de las aprobaciones a DTOs (archivo aparte para no chocar al unir ramas).</summary>
public static class MapeosRegistroUso
{
    public static RegistroUsoRespuestaDto ADto(this RegistroDeUso r) => new(
        r.IdRegistro,
        r.IdReserva,
        r.IdUsuarioRecepcion,
        r.UsuarioRecepcion?.Nombre ?? string.Empty,
        r.Entrega,
        r.Devolucion,
        r.EstadoDevolucion,
        r.Observacion,
        r.RequiereRevision);

    public static AprobacionRespuestaDto ADto(this Aprobacion a) => new(
        a.IdAprobacion,
        a.IdReserva,
        a.IdAprobador,
        a.Aprobador?.Nombre ?? string.Empty,
        a.Aprobada,
        a.Comentario,
        a.Fecha);
}
