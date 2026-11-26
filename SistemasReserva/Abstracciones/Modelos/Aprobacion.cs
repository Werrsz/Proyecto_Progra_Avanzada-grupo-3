namespace Abstracciones.Modelos;

/// <summary>Decisión de un aprobador sobre una reserva (aprobada o rechazada) con su comentario. Es un registro: no se edita.</summary>
public class Aprobacion
{
    public int IdAprobacion { get; set; }
    public int IdReserva { get; set; }
    public int IdAprobador { get; set; }
    public bool Aprobada { get; set; }
    public string? Comentario { get; set; }
    public DateTime Fecha { get; set; }

    public Usuario? Aprobador { get; set; }
}