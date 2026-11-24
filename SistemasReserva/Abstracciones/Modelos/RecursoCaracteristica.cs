namespace Abstracciones.Modelos;

/// <summary>Tabla intermedia muchos a muchos Recurso–Característica que lleva datos (Cantidad).</summary>
public class RecursoCaracteristica
{
    public int IdRecurso { get; set; }
    public int IdCaracteristica { get; set; }
    public int Cantidad { get; set; }

    public Caracteristica? Caracteristica { get; set; }
}
