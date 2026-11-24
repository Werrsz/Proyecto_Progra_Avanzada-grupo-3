using Abstracciones.DTOs.Bloqueo;

namespace Abstracciones.Interfaces.Flujo.IBloqueoFlujo;

public interface IBloqueoFlujo
{
    Task<List<BloqueoRespuestaDto>> ListarPorRecurso(int idRecurso);
    Task<BloqueoRespuestaDto> ObtenerBloqueo(int idRecurso, int idBloqueo);
    Task<BloqueoRespuestaDto> CrearBloqueo(int idRecurso, BloqueoGuardarDto bloqueo);
    Task<BloqueoRespuestaDto> ModificarBloqueo(int idRecurso, int idBloqueo, BloqueoGuardarDto bloqueo);
    Task EliminarBloqueo(int idRecurso, int idBloqueo);
}
