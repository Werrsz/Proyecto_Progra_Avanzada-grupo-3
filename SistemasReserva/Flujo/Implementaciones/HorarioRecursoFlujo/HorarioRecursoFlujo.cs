using Abstracciones.DTOs.Horario;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IHorarioRecursoDA;
using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Interfaces.Flujo.IHorarioRecursoFlujo;
using Flujo.Mapeos;

namespace Flujo.Implementaciones.HorarioRecursoFlujo;

public class HorarioRecursoFlujo(IHorarioRecursoDa horarioDa, IRecursoDa recursoDa) : IHorarioRecursoFlujo
{
    public async Task<List<HorarioRespuestaDto>> ListarPorRecurso(int idRecurso)
    {
        await ValidarRecurso(idRecurso);
        return (await horarioDa.ListarPorRecurso(idRecurso)).Select(h => h.ADto()).ToList();
    }

    public async Task<HorarioRespuestaDto> ObtenerHorario(int idRecurso, int idHorario) =>
        (await horarioDa.ObtenerHorario(idRecurso, idHorario) ?? throw NoEncontrado(idHorario)).ADto();

    public async Task<HorarioRespuestaDto> CrearHorario(int idRecurso, HorarioGuardarDto dto)
    {
        await ValidarRecurso(idRecurso);
        await ValidarHorario(idRecurso, dto, excluirIdHorario: null);
        return (await horarioDa.CrearHorario(dto.AEntidad(idRecurso))).ADto();
    }

    public async Task<HorarioRespuestaDto> ModificarHorario(int idRecurso, int idHorario, HorarioGuardarDto dto)
    {
        await ValidarHorario(idRecurso, dto, excluirIdHorario: idHorario);
        var modificado = await horarioDa.ModificarHorario(idRecurso, idHorario, dto.AEntidad(idRecurso))
                         ?? throw NoEncontrado(idHorario);
        return modificado.ADto();
    }

    public async Task EliminarHorario(int idRecurso, int idHorario)
    {
        if (!await horarioDa.EliminarHorario(idRecurso, idHorario)) throw NoEncontrado(idHorario);
    }

    private async Task ValidarHorario(int idRecurso, HorarioGuardarDto dto, int? excluirIdHorario)
    {
        // También lo valida el atributo [FinPosteriorAInicio]; se repite aquí porque Flujo no confía en la capa HTTP.
        if (dto.HoraCierre <= dto.HoraApertura)
            throw new ReglaNegocioException("RANGO-INVALIDO", "La hora de cierre debe ser posterior a la de apertura.");
        if (await horarioDa.ExisteDia(idRecurso, dto.DiaSemana, excluirIdHorario))
            throw new ConflictoException($"El recurso ya tiene un horario para el {Formatos.Dia(dto.DiaSemana)}.");
    }

    private async Task ValidarRecurso(int idRecurso)
    {
        if (await recursoDa.ObtenerRecurso(idRecurso) is null)
            throw new NoEncontradoException($"No existe el recurso {idRecurso}.");
    }

    private static NoEncontradoException NoEncontrado(int idHorario) => new($"No existe el horario {idHorario} para este recurso.");
}
