using Abstracciones.DTOs.Horario;

namespace Abstracciones.Interfaces.Flujo.IHorarioRecursoFlujo;

public interface IHorarioRecursoFlujo
{
    Task<List<HorarioRespuestaDto>> ListarPorRecurso(int idRecurso);
    Task<HorarioRespuestaDto> ObtenerHorario(int idRecurso, int idHorario);
    Task<HorarioRespuestaDto> CrearHorario(int idRecurso, HorarioGuardarDto horario);
    Task<HorarioRespuestaDto> ModificarHorario(int idRecurso, int idHorario, HorarioGuardarDto horario);
    Task EliminarHorario(int idRecurso, int idHorario);
}
