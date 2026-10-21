using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Interfaces.Flujo.IRecursoFlujo;
using Abstracciones.Modelos;

namespace Flujo.Implementaciones.RecursoFlujo;

public class RecursoFlujo : IRecursoFlujo
{
    private readonly IRecursoDa _recursoDa;

    public RecursoFlujo(IRecursoDa recursoDa)
    {
        _recursoDa = recursoDa;
    }

    public async Task<List<Recurso>> ListarTodos()
    {
        return await _recursoDa.ListarTodos();
    }

    public async Task<Recurso> ObtenerRecurso(int id)
    {
        return await _recursoDa.ObtenerRecurso(id);
    }

    public async Task<Recurso> CrearRecurso(Recurso recurso)
    {
        return await _recursoDa.CrearRecurso(recurso);
    }

    public async Task<Recurso> ModificarRecurso(int id, Recurso recurso)
    {
        return await _recursoDa.ModificarRecurso(id, recurso);
    }

    public async Task<bool> EliminarRecurso(int id)
    {
        return await _recursoDa.EliminarRecurso(id);
    }
}
