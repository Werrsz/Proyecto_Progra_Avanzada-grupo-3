using Abstracciones.Interfaces.DA.IRecursoCaracteristicaDA;
using Abstracciones.Modelos;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Implementaciones.RecursoCaracteristicaDa;

public class RecursoCaracteristicaDa(ContextoDb contexto) : IRecursoCaracteristicaDa
{
    private IQueryable<RecursoCaracteristica> ConCaracteristica() =>
        contexto.RecursoCaracteristicas.AsNoTracking().Include(rc => rc.Caracteristica);

    public async Task<List<RecursoCaracteristica>> ListarPorRecurso(int idRecurso) =>
        await ConCaracteristica().Where(rc => rc.IdRecurso == idRecurso).ToListAsync();

    public async Task<RecursoCaracteristica?> Obtener(int idRecurso, int idCaracteristica) =>
        await ConCaracteristica().FirstOrDefaultAsync(rc => rc.IdRecurso == idRecurso && rc.IdCaracteristica == idCaracteristica);

    public async Task<RecursoCaracteristica> Asignar(RecursoCaracteristica recursoCaracteristica)
    {
        contexto.RecursoCaracteristicas.Add(recursoCaracteristica);
        await contexto.SaveChangesAsync();
        return recursoCaracteristica;
    }

    public async Task<RecursoCaracteristica?> ModificarCantidad(int idRecurso, int idCaracteristica, int cantidad)
    {
        var existente = await contexto.RecursoCaracteristicas.FindAsync(idRecurso, idCaracteristica);
        if (existente is null) return null;

        existente.Cantidad = cantidad;
        await contexto.SaveChangesAsync();
        return existente;
    }

    public async Task<bool> Quitar(int idRecurso, int idCaracteristica) =>
        await contexto.RecursoCaracteristicas
            .Where(rc => rc.IdRecurso == idRecurso && rc.IdCaracteristica == idCaracteristica)
            .ExecuteDeleteAsync() > 0;
}
