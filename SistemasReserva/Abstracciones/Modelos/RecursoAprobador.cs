namespace Abstracciones.Modelos;

/// <summary>Usuario con rol Aprobador responsable de aprobar las reservas de un recurso (RN-09).</summary>
public class RecursoAprobador
{
    public int IdRecurso { get; set; }
    public int IdUsuario { get; set; }

    public Usuario? Usuario { get; set; }
}
