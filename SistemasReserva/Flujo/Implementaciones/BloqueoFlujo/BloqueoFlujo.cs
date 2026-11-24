using Abstracciones.DTOs.Bloqueo;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IBloqueoDA;
using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Interfaces.Flujo.IBloqueoFlujo;
using Flujo.Mapeos;

namespace Flujo.Implementaciones.BloqueoFlujo;

public class BloqueoFlujo(IBloqueoDa bloqueoDa, IRecursoDa recursoDa) : IBloqueoFlujo
{
    public async Task<List<BloqueoRespuestaDto>> ListarPorRecurso(int idRecurso)
    {
        await ValidarRecurso(idRecurso);
        return (await bloqueoDa.ListarPorRecurso(idRecurso)).Select(b => b.ADto()).ToList();
    }

    public async Task<BloqueoRespuestaDto> ObtenerBloqueo(int idRecurso, int idBloqueo) =>
        (await bloqueoDa.ObtenerBloqueo(idRecurso, idBloqueo) ?? throw NoEncontrado(idBloqueo)).ADto();

    public async Task<BloqueoRespuestaDto> CrearBloqueo(int idRecurso, BloqueoGuardarDto dto)
    {
        await ValidarRecurso(idRecurso);
        ValidarRango(dto);
        return (await bloqueoDa.CrearBloqueo(dto.AEntidad(idRecurso))).ADto();
    }

    public async Task<BloqueoRespuestaDto> ModificarBloqueo(int idRecurso, int idBloqueo, BloqueoGuardarDto dto)
    {
        ValidarRango(dto);
        var modificado = await bloqueoDa.ModificarBloqueo(idRecurso, idBloqueo, dto.AEntidad(idRecurso))
                         ?? throw NoEncontrado(idBloqueo);
        return modificado.ADto();
    }

    public async Task EliminarBloqueo(int idRecurso, int idBloqueo)
    {
        if (!await bloqueoDa.EliminarBloqueo(idRecurso, idBloqueo)) throw NoEncontrado(idBloqueo);
    }

    private static void ValidarRango(BloqueoGuardarDto dto)
    {
        if (dto.Fin <= dto.Inicio)
            throw new ReglaNegocioException("RANGO-INVALIDO", "El fin del bloqueo debe ser posterior al inicio.");
    }

    private async Task ValidarRecurso(int idRecurso)
    {
        if (await recursoDa.ObtenerRecurso(idRecurso) is null)
            throw new NoEncontradoException($"No existe el recurso {idRecurso}.");
    }

    private static NoEncontradoException NoEncontrado(int idBloqueo) => new($"No existe el bloqueo {idBloqueo} para este recurso.");
}
