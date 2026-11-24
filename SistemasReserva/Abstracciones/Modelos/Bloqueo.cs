namespace Abstracciones.Modelos;

/// <summary>Bloqueo puntual de un recurso (por ejemplo, mantenimiento).</summary>
public class Bloqueo
{
    public int IdBloqueo { get; set; }
    public int IdRecurso { get; set; }
    public DateTime Inicio { get; set; }
    public DateTime Fin { get; set; }
    public string Motivo { get; set; } = string.Empty;
}
