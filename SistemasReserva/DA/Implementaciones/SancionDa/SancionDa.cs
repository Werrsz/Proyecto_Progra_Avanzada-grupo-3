using Abstracciones.Enums;
using Abstracciones.Interfaces.DA.ISancionDA;
using Abstracciones.Modelos;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Implementaciones.SancionDa;

/// <summary>Una sanción nunca se borra. Vencer y levantar usan una sola actualización condicionada, así son atómicas e idempotentes.</summary>
public class SancionDa(ContextoDb contexto) : ISancionDa
{
    private IQueryable<Sancion> ConUsuarios() =>
        contexto.Sanciones
            .AsNoTracking()
            .Include(s => s.Sancionado)
            .Include(s => s.Sancionador)
            .Include(s => s.UsuarioLevanto);

    public async Task<Sancion> Crear(Sancion sancion)
    {
        contexto.Sanciones.Add(sancion);
        await contexto.SaveChangesAsync();
        return sancion;
    }

    public async Task<Sancion?> Obtener(int idSancion) =>
        await ConUsuarios().FirstOrDefaultAsync(s => s.IdSancion == idSancion);

    public async Task<Sancion?> ObtenerActiva(int idUsuario, DateTime ahora) =>
        await contexto.Sanciones
            .AsNoTracking()
            .Where(s => s.IdSancionado == idUsuario && s.Activo && s.FechaFin > ahora)
            .OrderByDescending(s => s.FechaFin)
            .FirstOrDefaultAsync();

    public async Task<Sancion?> ObtenerUltimaAutomatica(int idUsuario) =>
        await contexto.Sanciones
            .AsNoTracking()
            .Where(s => s.IdSancionado == idUsuario && s.Tipo == TipoSancion.Automatica)
            .OrderByDescending(s => s.FechaInicio)
            .FirstOrDefaultAsync();

    public async Task<bool> ExistePorRegistro(int idRegistro) =>
        await contexto.Sanciones.AnyAsync(s => s.IdRegistro == idRegistro);

    public async Task<(List<Sancion> Elementos, int Total)> Listar(SancionConsulta c)
    {
        var ahora = c.Ahora;
        var consulta = ConUsuarios();

        // Los mismos criterios con los que Flujo calcula el estado que se muestra (MapeosSancion.CalcularEstado).
        consulta = c.Estado switch
        {
            EstadoSancion.Activa => consulta.Where(s => s.Activo && s.FechaFin > ahora),
            EstadoSancion.Vencida => consulta.Where(s => s.FechaLevantada == null && (!s.Activo || s.FechaFin <= ahora)),
            EstadoSancion.Levantada => consulta.Where(s => s.FechaLevantada != null),
            _ => consulta
        };

        var total = await consulta.CountAsync();

        var elementos = await consulta
            .OrderByDescending(s => s.FechaInicio).ThenByDescending(s => s.IdSancion)
            .Skip((c.Pagina - 1) * c.Tamano)
            .Take(c.Tamano)
            .ToListAsync();

        return (elementos, total);
    }

    public async Task<int> ContarAusencias(int idUsuario, DateTime desde) =>
        await contexto.Reservas
            .AsNoTracking()
            .CountAsync(r => r.IdUsuarioSolicita == idUsuario && r.Estado == EstadoReserva.NoShow && r.FechaInicio >= desde);

    public async Task<List<int>> ListarUsuariosConAusencias(DateTime desde, int minimo, DateTime ahora) =>
        await contexto.Reservas
            .AsNoTracking()
            .Where(r => r.Estado == EstadoReserva.NoShow && r.FechaInicio >= desde)
            .GroupBy(r => r.IdUsuarioSolicita)
            .Where(g => g.Count() >= minimo
                        && !contexto.Sanciones.Any(s => s.IdSancionado == g.Key && s.Activo && s.FechaFin > ahora))
            .Select(g => g.Key)
            .ToListAsync();

    public async Task<List<int>> ListarVencidas(DateTime ahora) =>
        await contexto.Sanciones
            .AsNoTracking()
            .Where(s => s.Activo && s.FechaFin <= ahora)
            .OrderBy(s => s.FechaFin)
            .Select(s => s.IdSancion)
            .ToListAsync();

    public async Task<bool> Vencer(int idSancion, DateTime ahora) =>
        await contexto.Sanciones
            .Where(s => s.IdSancion == idSancion && s.Activo && s.FechaFin <= ahora)
            .ExecuteUpdateAsync(set => set.SetProperty(s => s.Activo, false)) > 0;

    public async Task<bool> Levantar(int idSancion, int idAdministrador, DateTime ahora) =>
        await contexto.Sanciones
            .Where(s => s.IdSancion == idSancion && s.Activo && s.FechaFin > ahora)
            .ExecuteUpdateAsync(set => set
                .SetProperty(s => s.Activo, false)
                .SetProperty(s => s.IdUsuarioLevanto, idAdministrador)
                .SetProperty(s => s.FechaLevantada, ahora)) > 0;
}
