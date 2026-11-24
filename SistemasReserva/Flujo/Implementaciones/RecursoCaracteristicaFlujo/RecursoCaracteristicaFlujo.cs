using Abstracciones.DTOs.Recurso;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.ICaracteristicaDA;
using Abstracciones.Interfaces.DA.IRecursoCaracteristicaDA;
using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Interfaces.Flujo.IRecursoCaracteristicaFlujo;
using Abstracciones.Modelos;
using Flujo.Mapeos;

namespace Flujo.Implementaciones.RecursoCaracteristicaFlujo;

public class RecursoCaracteristicaFlujo(
    IRecursoCaracteristicaDa recursoCaracteristicaDa,
    IRecursoDa recursoDa,
    ICaracteristicaDa caracteristicaDa) : IRecursoCaracteristicaFlujo
{
    public async Task<List<RecursoCaracteristicaRespuestaDto>> ListarPorRecurso(int idRecurso)
    {
        await ValidarRecurso(idRecurso);
        return (await recursoCaracteristicaDa.ListarPorRecurso(idRecurso)).Select(rc => rc.ADto()).ToList();
    }

    public async Task<RecursoCaracteristicaRespuestaDto> Asignar(int idRecurso, RecursoCaracteristicaAsignarDto dto)
    {
        await ValidarRecurso(idRecurso);
        if (await caracteristicaDa.ObtenerCaracteristica(dto.IdCaracteristica) is null)
            throw new NoEncontradoException($"No existe la característica {dto.IdCaracteristica}.");
        if (await recursoCaracteristicaDa.Obtener(idRecurso, dto.IdCaracteristica) is not null)
            throw new ConflictoException("La característica ya está asignada a este recurso; modifique su cantidad.");

        await recursoCaracteristicaDa.Asignar(new RecursoCaracteristica
        {
            IdRecurso = idRecurso,
            IdCaracteristica = dto.IdCaracteristica,
            Cantidad = dto.Cantidad
        });
        return (await recursoCaracteristicaDa.Obtener(idRecurso, dto.IdCaracteristica))!.ADto();
    }

    public async Task<RecursoCaracteristicaRespuestaDto> ModificarCantidad(int idRecurso, int idCaracteristica, RecursoCaracteristicaCantidadDto dto)
    {
        _ = await recursoCaracteristicaDa.ModificarCantidad(idRecurso, idCaracteristica, dto.Cantidad)
            ?? throw NoAsignada();
        return (await recursoCaracteristicaDa.Obtener(idRecurso, idCaracteristica))!.ADto();
    }

    public async Task Quitar(int idRecurso, int idCaracteristica)
    {
        if (!await recursoCaracteristicaDa.Quitar(idRecurso, idCaracteristica)) throw NoAsignada();
    }

    private async Task ValidarRecurso(int idRecurso)
    {
        if (await recursoDa.ObtenerRecurso(idRecurso) is null)
            throw new NoEncontradoException($"No existe el recurso {idRecurso}.");
    }

    private static NoEncontradoException NoAsignada() => new("La característica no está asignada a este recurso.");
}
