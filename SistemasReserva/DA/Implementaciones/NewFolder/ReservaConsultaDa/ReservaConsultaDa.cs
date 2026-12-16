using Abstracciones.Enums;
using Abstracciones.Interfaces.DA.IReservaConsultaDA;
using Abstracciones.Modelos;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Implementaciones.ReservaConsultaDa;

public class ReservaConsultaDa(ContextoDb contexto) : IReservaConsultaDa
{
    public async Task<(List<Reserva> Elementos, int Total)> Listar(ReservaConsulta c)
    {
        IQueryable<Reserva> consulta = contexto.Reservas
            .AsNoTracking()
            .Include(r => r.Recurso)
            .Include(r => r.Usuario);

        if (c.IdSolicitante is { } solicitante)
            consulta = consulta.Where(r => r.IdUsuarioSolicita == solicitante);

        if (c.ExcluirSolicitante is { } excluido)
            consulta = consulta.Where(r => r.IdUsuarioSolicita != excluido);

        // RN-09: el aprobador solo ve las reservas de los recursos de los que es responsable.
        if (c.IdAprobador is { } aprobador)
            consulta = consulta.Where(r => contexto.RecursoAprobadores
                .Any(a => a.IdRecurso == r.IdRecurso && a.IdUsuario == aprobador));

        if (c.Estado is { } estado)
            consulta = consulta.Where(r => r.Estado == estado);

        if (!string.IsNullOrWhiteSpace(c.Buscar))
        {
            var texto = c.Buscar.Trim();
            consulta = consulta.Where(r => r.Recurso!.Nombre.Contains(texto) || r.Recurso!.Codigo.Contains(texto));
        }

        var total = await consulta.CountAsync();

        var ordenada = c.Ascendente
            ? consulta.OrderBy(r => r.FechaInicio)
            : consulta.OrderByDescending(r => r.FechaInicio);

        var elementos = await ordenada
            .Skip((c.Pagina - 1) * c.Tamano)
            .Take(c.Tamano)
            .ToListAsync();

        return (elementos, total);
    }

    public async Task<List<Reserva>> ListarHistorialParaMl() =>
        await contexto.Reservas
            .AsNoTracking()
            .Include(r => r.Recurso)
            .Where(r => r.Estado == EstadoReserva.Completada || r.Estado == EstadoReserva.NoShow)
            .OrderBy(r => r.FechaInicio)
            .ToListAsync();

    public async Task<List<Reserva>> ListarOcupadasEnRango(int idRecurso, DateTime desde, DateTime hastaExclusivo) =>
        await contexto.Reservas
            .AsNoTracking()
            .Where(r => r.IdRecurso == idRecurso
                        && (r.Estado == EstadoReserva.Aprobada || r.Estado == EstadoReserva.EnUso)
                        && r.FechaInicio < hastaExclusivo
                        && r.FechaFin > desde)
            .OrderBy(r => r.FechaInicio)
            .ToListAsync();
}