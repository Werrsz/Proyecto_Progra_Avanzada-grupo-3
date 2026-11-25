using Abstracciones.Enums;

namespace Abstracciones.Modelos;

/// <summary>
/// Registro inmutable de un cambio de estado de una reserva (RG-02). No tiene operaciones de
/// modificar ni borrar en ninguna capa. IdUsuario nulo significa que lo hizo el Sistema (tareas automáticas).
/// </summary>
public class BitacoraReserva
{
    public int IdBitacora { get; set; }
    public int IdReserva { get; set; }
    public int? IdUsuario { get; set; }
    public EstadoReserva? EstadoAnterior { get; set; }
    public EstadoReserva EstadoNuevo { get; set; }
    public string? Comentario { get; set; }
    public DateTime Fecha { get; set; }

    public Usuario? Usuario { get; set; }
}
