using Abstracciones.DTOs.Recurso;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IBloqueoDA;
using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Interfaces.Flujo.IValidadores;
using Flujo.Mapeos;

namespace Flujo.Implementaciones.Validadores;

/// <summary>
/// RN-02: la reserva debe estar dentro del horario del recurso, fuera de los bloqueos,
/// y los asistentes no pueden superar la capacidad.
/// </summary>
public class ValidadorDisponibilidadRecurso(IRecursoDa recursoDa, IBloqueoDa bloqueoDa) : IValidadorDisponibilidadRecurso
{
    public const string CodigoRegla = "RN-02";

    public async Task<DisponibilidadRespuestaDto> Evaluar(int idRecurso, DateTime inicio, DateTime fin, int asistentes)
    {
        var recurso = await recursoDa.ObtenerRecurso(idRecurso)
                      ?? throw new NoEncontradoException($"No existe el recurso {idRecurso}.");

        if (!recurso.Activo)
            return NoDisponible("El recurso está inactivo.");

        if (fin <= inicio)
            return NoDisponible("La hora de fin debe ser posterior a la de inicio.");

        if (inicio.Date != fin.Date)
            return NoDisponible("La reserva debe empezar y terminar el mismo día.");

        if (asistentes < 1)
            return NoDisponible("La reserva debe tener al menos un asistente.");

        if (asistentes > recurso.Capacidad)
            return NoDisponible($"Los asistentes ({asistentes}) superan la capacidad del recurso ({recurso.Capacidad}).");

        var horario = recurso.Horarios.FirstOrDefault(h => h.DiaSemana == inicio.DayOfWeek);
        if (horario is null)
            return NoDisponible($"El recurso no tiene horario de atención el {Formatos.Dia(inicio.DayOfWeek)}.");

        var horaInicio = TimeOnly.FromDateTime(inicio);
        var horaFin = TimeOnly.FromDateTime(fin);
        if (horaInicio < horario.HoraApertura || horaFin > horario.HoraCierre)
            return NoDisponible($"Fuera del horario del recurso ({Formatos.Hora(horario.HoraApertura)}–{Formatos.Hora(horario.HoraCierre)}).");

        var bloqueos = await bloqueoDa.ListarSolapados(idRecurso, inicio, fin);
        if (bloqueos.Count > 0)
        {
            var bloqueo = bloqueos[0];
            return NoDisponible($"El recurso está bloqueado del {Formatos.FechaHora(bloqueo.Inicio)} al {Formatos.FechaHora(bloqueo.Fin)}: {bloqueo.Motivo}.");
        }

        return new DisponibilidadRespuestaDto(true, null);
    }

    public async Task Validar(int idRecurso, DateTime inicio, DateTime fin, int asistentes)
    {
        var resultado = await Evaluar(idRecurso, inicio, fin, asistentes);
        if (!resultado.Disponible)
            throw new ReglaNegocioException(CodigoRegla, resultado.Motivo!);
    }

    private static DisponibilidadRespuestaDto NoDisponible(string motivo) => new(false, motivo);
}
