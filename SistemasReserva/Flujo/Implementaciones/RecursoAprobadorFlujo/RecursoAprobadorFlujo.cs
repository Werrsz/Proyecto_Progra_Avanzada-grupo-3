using Abstracciones.DTOs.Recurso;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IRecursoAprobadorDA;
using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Interfaces.Flujo.IRecursoAprobadorFlujo;
using Abstracciones.Interfaces.Flujo.IValidadores;
using Abstracciones.Modelos;
using Flujo.Mapeos;

namespace Flujo.Implementaciones.RecursoAprobadorFlujo;

public class RecursoAprobadorFlujo(
    IRecursoAprobadorDa recursoAprobadorDa,
    IRecursoDa recursoDa,
    IValidadorAprobacion validadorAprobacion) : IRecursoAprobadorFlujo
{
    public async Task<List<AprobadorRespuestaDto>> ListarPorRecurso(int idRecurso)
    {
        await ValidarRecurso(idRecurso);
        return (await recursoAprobadorDa.ListarPorRecurso(idRecurso)).Select(a => a.ADto()).ToList();
    }

    public async Task<AprobadorRespuestaDto> Asignar(int idRecurso, AprobadorAsignarDto dto)
    {
        await ValidarRecurso(idRecurso);
        await validadorAprobacion.ValidarAprobador(dto.IdUsuario);
        if (await recursoAprobadorDa.Existe(idRecurso, dto.IdUsuario))
            throw new ConflictoException("El usuario ya es aprobador responsable de este recurso.");

        await recursoAprobadorDa.Asignar(new RecursoAprobador { IdRecurso = idRecurso, IdUsuario = dto.IdUsuario });
        return (await recursoAprobadorDa.ListarPorRecurso(idRecurso)).First(a => a.IdUsuario == dto.IdUsuario).ADto();
    }

    public async Task Quitar(int idRecurso, int idUsuario)
    {
        if (!await recursoAprobadorDa.Existe(idRecurso, idUsuario))
            throw new NoEncontradoException("El usuario no es aprobador responsable de este recurso.");

        await validadorAprobacion.ValidarRetiro(idRecurso, idUsuario);
        await recursoAprobadorDa.Quitar(idRecurso, idUsuario);
    }

    private async Task ValidarRecurso(int idRecurso)
    {
        if (await recursoDa.ObtenerRecurso(idRecurso) is null)
            throw new NoEncontradoException($"No existe el recurso {idRecurso}.");
    }
}
