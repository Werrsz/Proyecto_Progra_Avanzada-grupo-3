using Abstracciones.DTOs.Rol;

namespace Abstracciones.Interfaces.Flujo.IRolFlujo;

public interface IRolFlujo
{
    Task<List<RolRespuestaDto>> ListarTodos();
    Task<RolRespuestaDto> ObtenerRol(int idRol);
    Task<RolRespuestaDto> CrearRol(RolGuardarDto rol);
    Task<RolRespuestaDto> ModificarRol(int idRol, RolGuardarDto rol);
    Task EliminarRol(int idRol);
}
