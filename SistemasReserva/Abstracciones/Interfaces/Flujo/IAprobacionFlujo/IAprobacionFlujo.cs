using Abstracciones.DTOs.Reserva;

namespace Abstracciones.Interfaces.Flujo.IAprobacionFlujo;

public interface IAprobacionFlujo
{
    /// <summary>HU-10: aprueba una reserva Pendiente. RN-04, RN-09, RG-01 y RG-05.</summary>
    Task<ReservaRespuestaDto> Aprobar(int idAprobador, int idReserva, string? comentario);

    /// <summary>HU-10: rechaza una reserva Pendiente. El comentario es obligatorio.</summary>
    Task<ReservaRespuestaDto> Rechazar(int idAprobador, int idReserva, string? comentario);

    /// <summary>HU-08: el dueño cancela su reserva Pendiente o Aprobada antes de que empiece.</summary>
    Task<ReservaRespuestaDto> Cancelar(int idUsuario, int idReserva);
}