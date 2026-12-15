using Abstracciones.DTOs.RegistroUso;
using Abstracciones.DTOs.Reserva;

namespace Abstracciones.Interfaces.Flujo.IRegistroUsoFlujo;

/// <summary>Trabajo de Recepción: entrega y devolución de los recursos reservados.</summary>
public interface IRegistroUsoFlujo
{
    /// <summary>HU-11: entrega de una reserva Aprobada, desde su inicio y hasta los minutos de tolerancia después. Pasa a EnUso.</summary>
    Task<RegistroUsoRespuestaDto> RegistrarEntrega(int idRecepcion, int idReserva);

    /// <summary>HU-12: devolución de una reserva EnUso. Dañado o Incompleto exigen observación y quedan para revisión. Pasa a Completada.</summary>
    Task<RegistroUsoRespuestaDto> RegistrarDevolucion(int idRecepcion, int idReserva, DevolucionRegistrarDto devolucion);

    /// <summary>Registro de entrega y devolución de la reserva (404 si aún no se entregó).</summary>
    Task<RegistroUsoRespuestaDto> ObtenerPorReserva(int idReserva);

    /// <summary>Reservas Aprobadas, a la espera de que Recepción registre la entrega.</summary>
    Task<PaginaDto<ReservaRespuestaDto>> ListarPendientesDeEntrega(ReservaFiltroDto filtro);

    /// <summary>Reservas EnUso, a la espera de que Recepción registre la devolución.</summary>
    Task<PaginaDto<ReservaRespuestaDto>> ListarPendientesDeDevolucion(ReservaFiltroDto filtro);
}
