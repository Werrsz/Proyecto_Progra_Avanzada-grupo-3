using Abstracciones.Interfaces.DA.IBloqueoDA;
using Abstracciones.Modelos;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Implementaciones.BloqueoDa;

public class BloqueoDa(ContextoDb contexto) : IBloqueoDa
{
    public async Task<List<Bloqueo>> ListarPorRecurso(int idRecurso) =>
        await contexto.Bloqueos.AsNoTracking()
            .Where(b => b.IdRecurso == idRecurso)
            .OrderBy(b => b.Inicio)
            .ToListAsync();

    public async Task<Bloqueo?> ObtenerBloqueo(int idRecurso, int idBloqueo) =>
        await contexto.Bloqueos.AsNoTracking()
            .FirstOrDefaultAsync(b => b.IdRecurso == idRecurso && b.IdBloqueo == idBloqueo);

    // Dos rangos [a, b) y [c, d) se solapan cuando a < d y c < b.
    public async Task<List<Bloqueo>> ListarSolapados(int idRecurso, DateTime inicio, DateTime fin) =>
        await contexto.Bloqueos.AsNoTracking()
            .Where(b => b.IdRecurso == idRecurso && b.Inicio < fin && inicio < b.Fin)
            .OrderBy(b => b.Inicio)
            .ToListAsync();

    public async Task<Bloqueo> CrearBloqueo(Bloqueo bloqueo)
    {
        contexto.Bloqueos.Add(bloqueo);
        await contexto.SaveChangesAsync();
        return bloqueo;
    }

    public async Task<Bloqueo?> ModificarBloqueo(int idRecurso, int idBloqueo, Bloqueo bloqueo)
    {
        var existente = await contexto.Bloqueos
            .FirstOrDefaultAsync(b => b.IdRecurso == idRecurso && b.IdBloqueo == idBloqueo);
        if (existente is null) return null;

        existente.Inicio = bloqueo.Inicio;
        existente.Fin = bloqueo.Fin;
        existente.Motivo = bloqueo.Motivo;
        await contexto.SaveChangesAsync();
        return existente;
    }

    public async Task<bool> EliminarBloqueo(int idRecurso, int idBloqueo) =>
        await contexto.Bloqueos
            .Where(b => b.IdRecurso == idRecurso && b.IdBloqueo == idBloqueo)
            .ExecuteDeleteAsync() > 0;
}
