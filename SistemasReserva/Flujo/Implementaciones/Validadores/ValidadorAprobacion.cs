using Abstracciones.Constantes;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IRecursoAprobadorDA;
using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Interfaces.DA.IUsuarioDA;
using Abstracciones.Interfaces.Flujo.IValidadores;

namespace Flujo.Implementaciones.Validadores;

/// <summary>
/// RN-09 (regla adicional del grupo): un recurso que requiere aprobación debe tener al menos un
/// aprobador responsable con rol Aprobador, y solo sus responsables pueden aprobar sus reservas.
/// </summary>
public class ValidadorAprobacion(
    IUsuarioDa usuarioDa,
    IRecursoDa recursoDa,
    IRecursoAprobadorDa recursoAprobadorDa) : IValidadorAprobacion
{
    public const string CodigoRegla = "RN-09";

    public async Task ValidarResponsables(bool requiereAprobacion, IReadOnlyCollection<int> idAprobadores)
    {
        if (requiereAprobacion && idAprobadores.Count == 0)
            throw new ReglaNegocioException(CodigoRegla,
                "Un recurso que requiere aprobación debe tener al menos un aprobador responsable.");

        foreach (var idUsuario in idAprobadores.Distinct())
            await ValidarAprobador(idUsuario);
    }

    public async Task ValidarRecursoConAprobacion(int idRecurso, bool requiereAprobacion)
    {
        if (requiereAprobacion && await recursoAprobadorDa.Contar(idRecurso) == 0)
            throw new ReglaNegocioException(CodigoRegla,
                "Asigne al menos un aprobador responsable antes de marcar el recurso como 'requiere aprobación'.");
    }

    public async Task ValidarAprobador(int idUsuario)
    {
        var usuario = await usuarioDa.ObtenerUsuario(idUsuario)
                      ?? throw new NoEncontradoException($"No existe el usuario {idUsuario}.");

        if (!usuario.Activo)
            throw new ReglaNegocioException(CodigoRegla, $"El usuario {usuario.Nombre} está desactivado y no puede ser aprobador.");

        if (usuario.Rol?.Nombre != Roles.Aprobador)
            throw new ReglaNegocioException(CodigoRegla, $"El usuario {usuario.Nombre} no tiene el rol {Roles.Aprobador}.");
    }

    public async Task ValidarRetiro(int idRecurso, int idUsuario)
    {
        var recurso = await recursoDa.ObtenerRecurso(idRecurso)
                      ?? throw new NoEncontradoException($"No existe el recurso {idRecurso}.");

        if (recurso.RequiereAprobacion && await recursoAprobadorDa.Contar(idRecurso) <= 1)
            throw new ReglaNegocioException(CodigoRegla,
                "No se puede quitar el último aprobador responsable de un recurso que requiere aprobación.");
    }

    public async Task<bool> PuedeAprobar(int idUsuario, int idRecurso) =>
        await recursoAprobadorDa.Existe(idRecurso, idUsuario);
}
