using Abstracciones.Interfaces.DA.IHorarioRecursoDA;
using Abstracciones.Modelos;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Implementaciones.HorarioRecursoDa;

public class HorarioRecursoDa(ContextoDb contexto) : IHorarioRecursoDa
{
    public async Task<List<HorarioRecurso>> ListarPorRecurso(int idRecurso) =>
        await contexto.HorariosRecurso.AsNoTracking()
            .Where(h => h.IdRecurso == idRecurso)
            .OrderBy(h => h.DiaSemana)
            .ToListAsync();

    public async Task<HorarioRecurso?> ObtenerHorario(int idRecurso, int idHorario) =>
        await contexto.HorariosRecurso.AsNoTracking()
            .FirstOrDefaultAsync(h => h.IdRecurso == idRecurso && h.IdHorario == idHorario);

    public async Task<bool> ExisteDia(int idRecurso, DayOfWeek diaSemana, int? excluirIdHorario = null) =>
        await contexto.HorariosRecurso.AnyAsync(h =>
            h.IdRecurso == idRecurso && h.DiaSemana == diaSemana && h.IdHorario != excluirIdHorario);

    public async Task<HorarioRecurso> CrearHorario(HorarioRecurso horario)
    {
        contexto.HorariosRecurso.Add(horario);
        await contexto.SaveChangesAsync();
        return horario;
    }

    public async Task<HorarioRecurso?> ModificarHorario(int idRecurso, int idHorario, HorarioRecurso horario)
    {
        var existente = await contexto.HorariosRecurso
            .FirstOrDefaultAsync(h => h.IdRecurso == idRecurso && h.IdHorario == idHorario);
        if (existente is null) return null;

        existente.DiaSemana = horario.DiaSemana;
        existente.HoraApertura = horario.HoraApertura;
        existente.HoraCierre = horario.HoraCierre;
        await contexto.SaveChangesAsync();
        return existente;
    }

    public async Task<bool> EliminarHorario(int idRecurso, int idHorario) =>
        await contexto.HorariosRecurso
            .Where(h => h.IdRecurso == idRecurso && h.IdHorario == idHorario)
            .ExecuteDeleteAsync() > 0;
}
