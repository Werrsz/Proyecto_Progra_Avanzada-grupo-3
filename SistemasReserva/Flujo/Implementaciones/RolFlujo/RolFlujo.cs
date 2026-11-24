using Abstracciones.DTOs.Rol;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IRolDA;
using Abstracciones.Interfaces.Flujo.IRolFlujo;
using Abstracciones.Modelos;
using Flujo.Mapeos;

namespace Flujo.Implementaciones.RolFlujo;

public class RolFlujo(IRolDa rolDa) : IRolFlujo
{
    public async Task<List<RolRespuestaDto>> ListarTodos() =>
        (await rolDa.ListarTodos()).Select(r => r.ADto()).ToList();

    public async Task<RolRespuestaDto> ObtenerRol(int idRol) =>
        (await rolDa.ObtenerRol(idRol) ?? throw NoEncontrado(idRol)).ADto();

    public async Task<RolRespuestaDto> CrearRol(RolGuardarDto rol)
    {
        var nombre = rol.Nombre.Trim();
        if (await rolDa.ExisteNombre(nombre))
            throw new ConflictoException($"Ya existe un rol con el nombre '{nombre}'.");

        return (await rolDa.CrearRol(new Rol { Nombre = nombre })).ADto();
    }

    public async Task<RolRespuestaDto> ModificarRol(int idRol, RolGuardarDto rol)
    {
        var nombre = rol.Nombre.Trim();
        if (await rolDa.ExisteNombre(nombre, idRol))
            throw new ConflictoException($"Ya existe un rol con el nombre '{nombre}'.");

        var modificado = await rolDa.ModificarRol(idRol, new Rol { Nombre = nombre }) ?? throw NoEncontrado(idRol);
        return modificado.ADto();
    }

    public async Task EliminarRol(int idRol)
    {
        if (await rolDa.TieneUsuarios(idRol))
            throw new ConflictoException("No se puede eliminar un rol que tiene usuarios asignados.");

        if (!await rolDa.EliminarRol(idRol)) throw NoEncontrado(idRol);
    }

    private static NoEncontradoException NoEncontrado(int idRol) => new($"No existe el rol {idRol}.");
}
