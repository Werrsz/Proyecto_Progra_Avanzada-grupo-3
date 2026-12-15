using Abstracciones.Enums;
using Abstracciones.Interfaces.DA.IReservaSeguimientoDA;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Implementaciones.ReservaSeguimientoDa;

public class ReservaSeguimientoDa(ContextoDb contexto) : IReservaSeguimientoDa
{
    public async Task<List<int>> ListarAprobadasConInicioAnteriorA(DateTime limite) =>
        await contexto.Reservas
            .AsNoTracking()
            .Where(r => r.Estado == EstadoReserva.Aprobada && r.FechaInicio < limite)
            .OrderBy(r => r.FechaInicio)
            .Select(r => r.IdReserva)
            .ToListAsync();

    public async Task<List<int>> ListarPendientesConInicioHasta(DateTime ahora) =>
        await contexto.Reservas
            .AsNoTracking()
            .Where(r => r.Estado == EstadoReserva.Pendiente && r.FechaInicio <= ahora)
            .OrderBy(r => r.FechaInicio)
            .Select(r => r.IdReserva)
            .ToListAsync();

    public async Task<int> ContarActivasFuturasDeRecurso(int idRecurso, DateTime desde) =>
        await contexto.Reservas
            .AsNoTracking()
            .CountAsync(r => r.IdRecurso == idRecurso
                             && r.FechaInicio > desde
                             && (r.Estado == EstadoReserva.Pendiente || r.Estado == EstadoReserva.Aprobada));
}
