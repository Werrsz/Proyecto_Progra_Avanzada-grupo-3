using Abstracciones.Enums;
using Abstracciones.Interfaces.DA.IRegistroUsoDA;
using Abstracciones.Modelos;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Implementaciones.RegistroUsoDa;

public class RegistroUsoDa(ContextoDb contexto) : IRegistroUsoDa
{
    public async Task<RegistroDeUso> Registrar(RegistroDeUso registro)
    {
        contexto.RegistrosUso.Add(registro);
        await contexto.SaveChangesAsync();
        return registro;
    }

    public async Task<RegistroDeUso?> ObtenerPorReserva(int idReserva) =>
        await contexto.RegistrosUso
            .AsNoTracking()
            .Include(r => r.UsuarioRecepcion)
            .FirstOrDefaultAsync(r => r.IdReserva == idReserva);

    public async Task<RegistroDeUso?> ObtenerPorId(int idRegistro) =>
        await contexto.RegistrosUso
            .AsNoTracking()
            .Include(r => r.Reserva)
            .FirstOrDefaultAsync(r => r.IdRegistro == idRegistro);

    public async Task<List<RegistroDeUso>> ListarParaRevision() =>
        await contexto.RegistrosUso
            .AsNoTracking()
            .Include(r => r.Reserva!).ThenInclude(res => res.Usuario)
            .Include(r => r.Reserva!).ThenInclude(res => res.Recurso)
            .Where(r => r.RequiereRevision && !contexto.Sanciones.Any(s => s.IdRegistro == r.IdRegistro))
            .OrderByDescending(r => r.Devolucion)
            .ToListAsync();

    public async Task<RegistroDeUso?> RegistrarDevolucion(
        int idRegistro, DateTime devolucion, EstadoDevolucion estado, string? observacion, bool requiereRevision)
    {
        var existente = await contexto.RegistrosUso.FirstOrDefaultAsync(r => r.IdRegistro == idRegistro);
        if (existente is null) return null;

        existente.Devolucion = devolucion;
        existente.EstadoDevolucion = estado;
        existente.Observacion = observacion;
        existente.RequiereRevision = requiereRevision;

        await contexto.SaveChangesAsync();
        return existente;
    }
}
