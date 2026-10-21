using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Modelos;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Implementaciones.RecursoDa;

public class RecursoDa : IRecursoDa
{
    private readonly ContextoDb _contexto;
    public RecursoDa(ContextoDb contexto) => _contexto = contexto;

    public async Task<List<Recurso>> ListarTodos() =>
        await _contexto.Recursos.AsNoTracking().ToListAsync();

    public async Task<Recurso> ObtenerRecurso(int id) =>
        await _contexto.Recursos.AsNoTracking().FirstOrDefaultAsync(x => x.IdRecurso == id)
        ?? throw new Exception("Recurso no encontrado");

    public async Task<Recurso> CrearRecurso(Recurso recurso)
    {
        _contexto.Recursos.Add(recurso);
        await _contexto.SaveChangesAsync();
        return recurso;
    }

    public async Task<Recurso> ModificarRecurso(int id, Recurso recurso)
    {
        try
        {
            var recursoModificar = await _contexto.Recursos.FindAsync(id);
            if (recursoModificar is null) throw new Exception("Recurso no encontrado");

            recursoModificar.Codigo = recurso.Codigo;
            recursoModificar.Nombre = recurso.Nombre;
            recursoModificar.Tipo = recurso.Tipo;
            recursoModificar.Capacidad = recurso.Capacidad;
            recursoModificar.Ubicacion = recurso.Ubicacion;
            recursoModificar.RequiereAprobacion = recurso.RequiereAprobacion;
            recursoModificar.Activo = recurso.Activo;

            await _contexto.SaveChangesAsync();
            return recursoModificar;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            throw new Exception("Error al modificar recurso", e);
        }
    }

    public async Task<bool> EliminarRecurso(int id)
    {
        try
        {
            var recursoEliminar = await _contexto.Recursos.FindAsync(id);
            if (recursoEliminar is null) throw new Exception("No se encontro el recurso a eliminar");

            _contexto.Recursos.Remove(recursoEliminar);
            await _contexto.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            throw new Exception("Error al eliminar recurso", e);
        }
    }
}
