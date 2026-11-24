using Abstracciones.Interfaces.DA.IRecursoAprobadorDA;
using Abstracciones.Modelos;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Implementaciones.RecursoAprobadorDa;

public class RecursoAprobadorDa(ContextoDb contexto) : IRecursoAprobadorDa
{
    public async Task<List<RecursoAprobador>> ListarPorRecurso(int idRecurso) =>
        await contexto.RecursoAprobadores.AsNoTracking()
            .Include(ra => ra.Usuario)
            .Where(ra => ra.IdRecurso == idRecurso)
            .ToListAsync();

    public async Task<bool> Existe(int idRecurso, int idUsuario) =>
        await contexto.RecursoAprobadores.AnyAsync(ra => ra.IdRecurso == idRecurso && ra.IdUsuario == idUsuario);

    public async Task<int> Contar(int idRecurso) =>
        await contexto.RecursoAprobadores.CountAsync(ra => ra.IdRecurso == idRecurso);

    public async Task<RecursoAprobador> Asignar(RecursoAprobador recursoAprobador)
    {
        contexto.RecursoAprobadores.Add(recursoAprobador);
        await contexto.SaveChangesAsync();
        return recursoAprobador;
    }

    public async Task<bool> Quitar(int idRecurso, int idUsuario) =>
        await contexto.RecursoAprobadores
            .Where(ra => ra.IdRecurso == idRecurso && ra.IdUsuario == idUsuario)
            .ExecuteDeleteAsync() > 0;
}
