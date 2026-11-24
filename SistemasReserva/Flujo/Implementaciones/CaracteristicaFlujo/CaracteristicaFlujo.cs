using Abstracciones.DTOs.Caracteristica;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.ICaracteristicaDA;
using Abstracciones.Interfaces.Flujo.ICaracteristicaFlujo;
using Abstracciones.Modelos;
using Flujo.Mapeos;

namespace Flujo.Implementaciones.CaracteristicaFlujo;

public class CaracteristicaFlujo(ICaracteristicaDa caracteristicaDa) : ICaracteristicaFlujo
{
    public async Task<List<CaracteristicaRespuestaDto>> ListarTodas() =>
        (await caracteristicaDa.ListarTodas()).Select(c => c.ADto()).ToList();

    public async Task<CaracteristicaRespuestaDto> ObtenerCaracteristica(int idCaracteristica) =>
        (await caracteristicaDa.ObtenerCaracteristica(idCaracteristica) ?? throw NoEncontrado(idCaracteristica)).ADto();

    public async Task<CaracteristicaRespuestaDto> CrearCaracteristica(CaracteristicaGuardarDto dto)
    {
        var nombre = dto.Nombre.Trim();
        if (await caracteristicaDa.ExisteNombre(nombre))
            throw new ConflictoException($"Ya existe la característica '{nombre}'.");

        return (await caracteristicaDa.CrearCaracteristica(new Caracteristica { Nombre = nombre })).ADto();
    }

    public async Task<CaracteristicaRespuestaDto> ModificarCaracteristica(int idCaracteristica, CaracteristicaGuardarDto dto)
    {
        var nombre = dto.Nombre.Trim();
        if (await caracteristicaDa.ExisteNombre(nombre, idCaracteristica))
            throw new ConflictoException($"Ya existe la característica '{nombre}'.");

        var modificada = await caracteristicaDa.ModificarCaracteristica(idCaracteristica, new Caracteristica { Nombre = nombre })
                         ?? throw NoEncontrado(idCaracteristica);
        return modificada.ADto();
    }

    public async Task EliminarCaracteristica(int idCaracteristica)
    {
        if (await caracteristicaDa.EstaEnUso(idCaracteristica))
            throw new ConflictoException("No se puede eliminar una característica asignada a algún recurso.");

        if (!await caracteristicaDa.EliminarCaracteristica(idCaracteristica)) throw NoEncontrado(idCaracteristica);
    }

    private static NoEncontradoException NoEncontrado(int id) => new($"No existe la característica {id}.");
}
