using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.DA.IHorarioRecursoDA;

public interface IHorarioRecursoDa
{
    Task<List<HorarioRecurso>> ListarPorRecurso(int idRecurso);
    Task<HorarioRecurso?> ObtenerHorario(int idRecurso, int idHorario);
    Task<bool> ExisteDia(int idRecurso, DayOfWeek diaSemana, int? excluirIdHorario = null);
    Task<HorarioRecurso> CrearHorario(HorarioRecurso horario);
    Task<HorarioRecurso?> ModificarHorario(int idRecurso, int idHorario, HorarioRecurso horario);
    Task<bool> EliminarHorario(int idRecurso, int idHorario);
}
