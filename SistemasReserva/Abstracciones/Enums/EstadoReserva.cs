namespace Abstracciones.Enums;

/// <summary>Estados de una reserva. Las transiciones permitidas (RG-01) las valida Flujo.</summary>
public enum EstadoReserva
{
    Pendiente,
    Aprobada,
    Rechazada,
    Cancelada,
    EnUso,
    Completada,
    NoShow
}
