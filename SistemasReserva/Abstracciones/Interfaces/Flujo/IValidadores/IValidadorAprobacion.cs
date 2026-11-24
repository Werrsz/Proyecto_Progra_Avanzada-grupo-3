namespace Abstracciones.Interfaces.Flujo.IValidadores;

/// <summary>
/// RN-09 (regla adicional del grupo): un recurso que requiere aprobación debe tener al menos un
/// aprobador responsable con rol Aprobador, y solo sus responsables pueden aprobar sus reservas.
/// </summary>
public interface IValidadorAprobacion
{
    /// <summary>Valida la lista de responsables al crear un recurso.</summary>
    Task ValidarResponsables(bool requiereAprobacion, IReadOnlyCollection<int> idAprobadores);

    /// <summary>Valida que el recurso que pasa a requerir aprobación ya tenga responsables.</summary>
    Task ValidarRecursoConAprobacion(int idRecurso, bool requiereAprobacion);

    /// <summary>Valida que el usuario exista, esté activo y tenga rol Aprobador.</summary>
    Task ValidarAprobador(int idUsuario);

    /// <summary>Impide quitar el último responsable de un recurso que requiere aprobación.</summary>
    Task ValidarRetiro(int idRecurso, int idUsuario);

    /// <summary>Indica si el usuario es responsable del recurso. Lo usará el flujo de Aprobación.</summary>
    Task<bool> PuedeAprobar(int idUsuario, int idRecurso);
}
