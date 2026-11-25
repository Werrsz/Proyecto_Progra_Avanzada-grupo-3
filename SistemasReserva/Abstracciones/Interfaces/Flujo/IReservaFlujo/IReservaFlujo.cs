using Abstracciones.DTOs.Reserva;

namespace Abstracciones.Interfaces.Flujo.IReservaFlujo;

public interface IReservaFlujo
{
    /// <summary>Crea la reserva del usuario aplicando RN-02, RN-03 y RN-01, y la registra en la bitácora (RG-02).</summary>
    Task<ReservaRespuestaDto> CrearReserva(int idUsuario, ReservaCrearDto reserva);

    /// <summary>Un usuario sin privilegios solo puede ver sus propias reservas (AccesoDenegadoException si es de otro).</summary>
    Task<ReservaRespuestaDto> ObtenerReserva(int idUsuarioSolicitante, bool puedeVerTodas, int idReserva);

    /// <summary>Historial completo de la reserva en orden cronológico (HU-16).</summary>
    Task<List<BitacoraRespuestaDto>> ObtenerBitacora(int idReserva);
}
