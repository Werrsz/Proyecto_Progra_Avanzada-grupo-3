using Abstracciones.DTOs.Recurso;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Interfaces.Flujo.IRecursoFlujo;
using Abstracciones.Interfaces.Flujo.IValidadores;
using Flujo.Mapeos;

namespace Flujo.Implementaciones.RecursoFlujo;

public class RecursoFlujo(
    IRecursoDa recursoDa,
    IValidadorAprobacion validadorAprobacion,
    IValidadorDesactivacionRecurso validadorDesactivacion) : IRecursoFlujo
{
    public async Task<List<RecursoRespuestaDto>> ListarTodos() =>
        (await recursoDa.ListarTodos()).Select(r => r.ADto()).ToList();

    public async Task<RecursoRespuestaDto> ObtenerRecurso(int idRecurso) =>
        (await recursoDa.ObtenerRecurso(idRecurso) ?? throw NoEncontrado(idRecurso)).ADto();

    public async Task<RecursoRespuestaDto> CrearRecurso(RecursoCrearDto dto)
    {
        var recurso = dto.AEntidad();
        if (await recursoDa.ExisteCodigo(recurso.Codigo))
            throw new ConflictoException($"Ya existe un recurso con el código '{recurso.Codigo}'.");

        // RN-09: si requiere aprobación, debe venir con al menos un aprobador responsable válido.
        await validadorAprobacion.ValidarResponsables(
            recurso.RequiereAprobacion, recurso.Aprobadores.Select(a => a.IdUsuario).ToList());

        var creado = await recursoDa.CrearRecurso(recurso);
        return await ObtenerRecurso(creado.IdRecurso);
    }

    public async Task<RecursoRespuestaDto> ModificarRecurso(int idRecurso, RecursoActualizarDto dto)
    {
        var recurso = dto.AEntidad();
        if (await recursoDa.ExisteCodigo(recurso.Codigo, idRecurso))
            throw new ConflictoException($"Ya existe un recurso con el código '{recurso.Codigo}'.");

        var existente = await recursoDa.ObtenerRecurso(idRecurso) ?? throw NoEncontrado(idRecurso);

        // RN-09: no puede pasar a requerir aprobación si no tiene responsables asignados.
        await validadorAprobacion.ValidarRecursoConAprobacion(idRecurso, recurso.RequiereAprobacion);

        // RN-09 (anteproyecto): desactivar un recurso con reservas activas futuras exige confirmación explícita.
        if (existente.Activo && !recurso.Activo)
            await validadorDesactivacion.Validar(idRecurso, dto.ConfirmarDesactivacion);

        _ = await recursoDa.ModificarRecurso(idRecurso, recurso) ?? throw NoEncontrado(idRecurso);
        return await ObtenerRecurso(idRecurso);
    }

    public async Task EliminarRecurso(int idRecurso)
    {
        if (!await recursoDa.EliminarRecurso(idRecurso)) throw NoEncontrado(idRecurso);
    }

    private static NoEncontradoException NoEncontrado(int idRecurso) => new($"No existe el recurso {idRecurso}.");
}
