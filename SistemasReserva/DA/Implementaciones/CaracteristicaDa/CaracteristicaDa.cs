using Abstracciones.Interfaces.DA.ICaracteristicaDA;
using Abstracciones.Modelos;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Implementaciones.CaracteristicaDa;

public class CaracteristicaDa(ContextoDb contexto) : ICaracteristicaDa
{
    public async Task<List<Caracteristica>> ListarTodas() =>
        await contexto.Caracteristicas.AsNoTracking().OrderBy(c => c.Nombre).ToListAsync();

    public async Task<Caracteristica?> ObtenerCaracteristica(int idCaracteristica) =>
        await contexto.Caracteristicas.AsNoTracking().FirstOrDefaultAsync(c => c.IdCaracteristica == idCaracteristica);

    public async Task<bool> ExisteNombre(string nombre, int? excluirIdCaracteristica = null) =>
        await contexto.Caracteristicas.AnyAsync(c => c.Nombre == nombre && c.IdCaracteristica != excluirIdCaracteristica);

    public async Task<bool> EstaEnUso(int idCaracteristica) =>
        await contexto.RecursoCaracteristicas.AnyAsync(rc => rc.IdCaracteristica == idCaracteristica);

    public async Task<Caracteristica> CrearCaracteristica(Caracteristica caracteristica)
    {
        contexto.Caracteristicas.Add(caracteristica);
        await contexto.SaveChangesAsync();
        return caracteristica;
    }

    public async Task<Caracteristica?> ModificarCaracteristica(int idCaracteristica, Caracteristica caracteristica)
    {
        var existente = await contexto.Caracteristicas.FindAsync(idCaracteristica);
        if (existente is null) return null;

        existente.Nombre = caracteristica.Nombre;
        await contexto.SaveChangesAsync();
        return existente;
    }

    public async Task<bool> EliminarCaracteristica(int idCaracteristica) =>
        await contexto.Caracteristicas.Where(c => c.IdCaracteristica == idCaracteristica).ExecuteDeleteAsync() > 0;
}
