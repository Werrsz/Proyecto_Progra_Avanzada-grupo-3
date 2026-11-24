using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Modelos;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Implementaciones.RecursoDa;

public class RecursoDa(ContextoDb contexto) : IRecursoDa
{
    private IQueryable<Recurso> ConDetalle() => contexto.Recursos
        .AsNoTracking()
        .AsSplitQuery()
        .Include(r => r.Caracteristicas).ThenInclude(rc => rc.Caracteristica)
        .Include(r => r.Horarios)
        .Include(r => r.Bloqueos)
        .Include(r => r.Aprobadores).ThenInclude(a => a.Usuario);

    public async Task<List<Recurso>> ListarTodos() =>
        await ConDetalle().OrderBy(r => r.Codigo).ToListAsync();

    public async Task<Recurso?> ObtenerRecurso(int idRecurso) =>
        await ConDetalle().FirstOrDefaultAsync(r => r.IdRecurso == idRecurso);

    public async Task<bool> ExisteCodigo(string codigo, int? excluirIdRecurso = null) =>
        await contexto.Recursos.AnyAsync(r => r.Codigo == codigo && r.IdRecurso != excluirIdRecurso);

    public async Task<Recurso> CrearRecurso(Recurso recurso)
    {
        contexto.Recursos.Add(recurso);
        await contexto.SaveChangesAsync();
        return recurso;
    }

    public async Task<Recurso?> ModificarRecurso(int idRecurso, Recurso recurso)
    {
        var existente = await contexto.Recursos.FindAsync(idRecurso);
        if (existente is null) return null;

        existente.Codigo = recurso.Codigo;
        existente.Nombre = recurso.Nombre;
        existente.Tipo = recurso.Tipo;
        existente.Capacidad = recurso.Capacidad;
        existente.Ubicacion = recurso.Ubicacion;
        existente.RequiereAprobacion = recurso.RequiereAprobacion;
        existente.Activo = recurso.Activo;

        await contexto.SaveChangesAsync();
        return existente;
    }

    public async Task<bool> EliminarRecurso(int idRecurso)
    {
        // Remove (no ExecuteDelete) para que EF aplique el borrado en cascada de horarios, bloqueos, etc.
        var existente = await contexto.Recursos.FindAsync(idRecurso);
        if (existente is null) return false;

        contexto.Recursos.Remove(existente);
        await contexto.SaveChangesAsync();
        return true;
    }
}
