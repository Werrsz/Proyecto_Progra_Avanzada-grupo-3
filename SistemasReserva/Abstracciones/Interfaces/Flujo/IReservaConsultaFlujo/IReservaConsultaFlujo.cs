using Abstracciones.DTOs.Reserva;

namespace Abstracciones.Interfaces.Flujo.IReservaConsultaFlujo;

public interface IReservaConsultaFlujo
{
    /// <summary>HU-09: el usuario ve solo sus propias reservas.</summary>
    Task<PaginaDto<ReservaRespuestaDto>> ListarMias(int idUsuario, ReservaFiltroDto filtro);

    /// <summary>HU-10: reservas Pendientes de los recursos que el aprobador administra, sin las suyas (RN-04).</summary>
    Task<PaginaDto<ReservaRespuestaDto>> ListarPendientesParaAprobar(int idAprobador, ReservaFiltroDto filtro);
}