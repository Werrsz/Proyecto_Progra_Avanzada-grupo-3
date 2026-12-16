using Abstracciones.DTOs.Reserva;
using Abstracciones.DTOs.Sancion;

namespace Abstracciones.Interfaces.Flujo.ISancionFlujo;

/// <summary>Gestión de sanciones por el administrador (HU-15) y su consulta.</summary>
public interface ISancionFlujo
{
    /// <summary>
    /// RN-07: sanción manual por una devolución Dañada o Incompleta. Exige motivo y duración; queda ligada al registro de uso
    /// y guarda quién la creó. 404 si no existe el registro, 400 si la devolución fue conforme, 409 si ya tiene sanción.
    /// </summary>
    Task<SancionRespuestaDto> CrearManual(int idAdministrador, SancionCrearDto dto);

    /// <summary>Levanta una sanción activa antes de su vencimiento y registra quién y cuándo. 409 si ya no está activa.</summary>
    Task<SancionRespuestaDto> Levantar(int idAdministrador, int idSancion);

    Task<SancionRespuestaDto> Obtener(int idSancion);

    Task<PaginaDto<SancionRespuestaDto>> Listar(SancionFiltroDto filtro);

    /// <summary>Devoluciones Dañadas o Incompletas que esperan revisión y aún no tienen sanción.</summary>
    Task<List<RegistroRevisionRespuestaDto>> ListarRegistrosParaRevision();
}
