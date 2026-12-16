using Abstracciones.Enums;
using Abstracciones.Interfaces.DA.IReporteDA;
using Abstracciones.Modelos;
using Abstracciones.Modelos.Reportes;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Implementaciones.ReporteDa;

/// <summary>Consultas de los reportes (HU-17): solo lectura, sin seguimiento de cambios.</summary>
public class ReporteDa(ContextoDb contexto) : IReporteDa
{
    /// <summary>
    /// Invoca el procedimiento almacenado creado en la migración "SancionesYReportes". FromSqlInterpolated convierte cada
    /// valor interpolado en un parámetro SQL (no se concatena texto: sin inyección SQL). Un procedimiento no se puede
    /// componer con más LINQ; por eso lo único que sigue es AsNoTracking y ToListAsync.
    /// </summary>
    public async Task<List<OcupacionRecursoFila>> OcupacionPorPeriodo(DateTime? desde, DateTime? hastaExclusivo) =>
        await contexto.OcupacionRecursoFilas
            .FromSqlInterpolated($"EXEC dbo.sp_ReporteOcupacionPorPeriodo @Desde = {desde}, @Hasta = {hastaExclusivo}")
            .AsNoTracking()
            .ToListAsync();

    public async Task<List<ReservasPorUsuarioFila>> ReservasPorUsuario(DateTime? desde, DateTime? hastaExclusivo)
    {
        var datos = await ReservasEnRango(desde, hastaExclusivo)
            .GroupBy(r => new { r.Usuario!.Nombre, r.Usuario.Correo })
            .Select(g => new
            {
                g.Key.Nombre,
                g.Key.Correo,
                Total = g.Count(),
                Completadas = g.Count(r => r.Estado == EstadoReserva.Completada),
                Canceladas = g.Count(r => r.Estado == EstadoReserva.Cancelada),
                Rechazadas = g.Count(r => r.Estado == EstadoReserva.Rechazada),
                NoShow = g.Count(r => r.Estado == EstadoReserva.NoShow)
            })
            .OrderByDescending(x => x.Total).ThenBy(x => x.Nombre)
            .ToListAsync();

        return datos.Select(x => new ReservasPorUsuarioFila(x.Nombre, x.Correo, x.Total, x.Completadas, x.Canceladas, x.Rechazadas, x.NoShow)).ToList();
    }

    public async Task<List<AusenciasSancionesFila>> AusenciasYSanciones(DateTime? desde, DateTime? hastaExclusivo, DateTime ahora)
    {
        var ausencias = ReservasEnRango(desde, hastaExclusivo).Where(r => r.Estado == EstadoReserva.NoShow);

        // La sanción cuenta en el período en el que empezó.
        var sanciones = contexto.Sanciones.AsNoTracking();
        if (desde is { } d) sanciones = sanciones.Where(s => s.FechaInicio >= d);
        if (hastaExclusivo is { } h) sanciones = sanciones.Where(s => s.FechaInicio < h);

        var datos = await contexto.Usuarios
            .AsNoTracking()
            .Select(u => new
            {
                u.Nombre,
                u.Correo,
                Ausencias = ausencias.Count(r => r.IdUsuarioSolicita == u.IdUsuario),
                Automaticas = sanciones.Count(s => s.IdSancionado == u.IdUsuario && s.Tipo == TipoSancion.Automatica),
                Manuales = sanciones.Count(s => s.IdSancionado == u.IdUsuario && s.Tipo == TipoSancion.Manual),
                Activa = contexto.Sanciones.Any(s => s.IdSancionado == u.IdUsuario && s.Activo && s.FechaFin > ahora)
            })
            .Where(x => x.Ausencias > 0 || x.Automaticas > 0 || x.Manuales > 0)
            .OrderByDescending(x => x.Ausencias).ThenBy(x => x.Nombre)
            .ToListAsync();

        return datos.Select(x => new AusenciasSancionesFila(x.Nombre, x.Correo, x.Ausencias, x.Automaticas, x.Manuales, x.Activa)).ToList();
    }

    public async Task<List<RecursoSolicitadoFila>> RecursosMasSolicitados(DateTime? desde, DateTime? hastaExclusivo)
    {
        var datos = await ReservasEnRango(desde, hastaExclusivo)
            .GroupBy(r => new { r.Recurso!.Codigo, r.Recurso.Nombre, r.Recurso.Tipo })
            .Select(g => new
            {
                g.Key.Codigo,
                g.Key.Nombre,
                g.Key.Tipo,
                Total = g.Count(),
                Minutos = g.Sum(r => EF.Functions.DateDiffMinute(r.FechaInicio, r.FechaFin))
            })
            .OrderByDescending(x => x.Total).ThenBy(x => x.Codigo)
            .ToListAsync();

        return datos.Select(x => new RecursoSolicitadoFila(x.Codigo, x.Nombre, x.Tipo, x.Total, Math.Round(x.Minutos / 60.0, 2))).ToList();
    }

    /// <summary>Reservas cuyo inicio cae en [desde, hastaExclusivo). Un extremo nulo no limita.</summary>
    private IQueryable<Reserva> ReservasEnRango(DateTime? desde, DateTime? hastaExclusivo)
    {
        var consulta = contexto.Reservas.AsNoTracking();
        if (desde is { } d) consulta = consulta.Where(r => r.FechaInicio >= d);
        if (hastaExclusivo is { } h) consulta = consulta.Where(r => r.FechaInicio < h);
        return consulta;
    }
}
