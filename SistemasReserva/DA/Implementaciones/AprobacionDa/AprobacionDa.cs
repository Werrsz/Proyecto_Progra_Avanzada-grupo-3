using Abstracciones.Interfaces.DA.IAprobacionDA;
using Abstracciones.Modelos;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Implementaciones.AprobacionDa;

public class AprobacionDa(ContextoDb contexto) : IAprobacionDa
{
    public async Task<Aprobacion> Registrar(Aprobacion aprobacion)
    {
        contexto.Aprobaciones.Add(aprobacion);
        await contexto.SaveChangesAsync();
        return aprobacion;
    }

    public async Task<List<Aprobacion>> ListarPorReserva(int idReserva) =>
        await contexto.Aprobaciones
            .AsNoTracking()
            .Include(a => a.Aprobador)
            .Where(a => a.IdReserva == idReserva)
            .OrderBy(a => a.Fecha).ThenBy(a => a.IdAprobacion)
            .ToListAsync();
}