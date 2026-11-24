using Abstracciones.Enums;

namespace Abstracciones.Modelos;

public class Recurso
{
    public int IdRecurso { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public TipoRecurso Tipo { get; set; }
    public int Capacidad { get; set; }
    public string? Ubicacion { get; set; }
    public bool RequiereAprobacion { get; set; }
    public bool Activo { get; set; } = true;

    public List<RecursoCaracteristica> Caracteristicas { get; set; } = [];
    public List<HorarioRecurso> Horarios { get; set; } = [];
    public List<Bloqueo> Bloqueos { get; set; } = [];
    public List<RecursoAprobador> Aprobadores { get; set; } = [];
}
