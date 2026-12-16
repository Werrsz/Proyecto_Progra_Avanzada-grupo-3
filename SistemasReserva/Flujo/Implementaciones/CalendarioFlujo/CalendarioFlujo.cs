using Abstracciones.DTOs.Recurso;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IBloqueoDA;
using Abstracciones.Interfaces.DA.IHorarioRecursoDA;
using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Interfaces.DA.IReservaConsultaDA;
using Abstracciones.Interfaces.Flujo.ICalendarioFlujo;

namespace Flujo.Implementaciones.CalendarioFlujo;

/// <summary>HU-19: calendario semanal de ocupación de un recurso activo (horarios, reservas Aprobada/EnUso y bloqueos).</summary>
public class CalendarioFlujo(
    IRecursoDa recursoDa,
    IHorarioRecursoDa horarioDa,
    IBloqueoDa bloqueoDa,
    IReservaConsultaDa reservaConsultaDa,
    TimeProvider reloj) : ICalendarioFlujo
{
    public const string CodigoRegla = "HU-19";

    public async Task<CalendarioSemanaDto> ObtenerSemana(int idRecurso, DateOnly? fechaReferencia)
    {
        var recurso = await recursoDa.ObtenerRecurso(idRecurso)
                      ?? throw new NoEncontradoException($"No existe el recurso {idRecurso}.");

        if (!recurso.Activo)
            throw new ReglaNegocioException(CodigoRegla, "Solo se puede consultar el calendario de recursos activos.");

        var refFecha = fechaReferencia ?? DateOnly.FromDateTime(reloj.GetLocalNow().DateTime);
        var diasDesdeLunes = ((int)refFecha.DayOfWeek + 6) % 7;
        var lunes = refFecha.AddDays(-diasDesdeLunes);
        var domingo = lunes.AddDays(6);

        var desde = lunes.ToDateTime(TimeOnly.MinValue);
        var hastaExclusivo = domingo.AddDays(1).ToDateTime(TimeOnly.MinValue);

        var horarios = (await horarioDa.ListarPorRecurso(idRecurso))
            .Select(h => new HorarioDiaDto(h.DiaSemana, h.HoraApertura, h.HoraCierre))
            .OrderBy(h => ((int)h.Dia + 6) % 7)
            .ToList();

        var ocupadas = await reservaConsultaDa.ListarOcupadasEnRango(idRecurso, desde, hastaExclusivo);
        var bloqueos = (await bloqueoDa.ListarPorRecurso(idRecurso))
            .Where(b => b.Inicio < hastaExclusivo && b.Fin > desde)
            .ToList();

        var bloques = new List<BloqueCalendarioDto>();

        foreach (var r in ocupadas)
        {
            bloques.Add(new BloqueCalendarioDto(
                r.FechaInicio,
                r.FechaFin,
                "Reserva",
                "Reservado",
                r.Estado.ToString()));
        }

        foreach (var b in bloqueos)
        {
            bloques.Add(new BloqueCalendarioDto(
                b.Inicio,
                b.Fin,
                "Bloqueo",
                string.IsNullOrWhiteSpace(b.Motivo) ? "Bloqueo por mantenimiento" : b.Motivo,
                null));
        }

        return new CalendarioSemanaDto(
            recurso.IdRecurso,
            recurso.Codigo,
            recurso.Nombre,
            lunes,
            domingo,
            horarios,
            bloques.OrderBy(x => x.Inicio).ToList());
    }
}
