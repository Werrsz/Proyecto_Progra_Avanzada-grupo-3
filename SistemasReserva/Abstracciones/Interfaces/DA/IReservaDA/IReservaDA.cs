using Abstracciones.Enums;
using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.DA.IReservaDA;

public interface IReservaDa
{
    /// <summary>Incluye el recurso y el usuario que solicita.</summary>
    Task<Reserva?> ObtenerReserva(int idReserva);

    Task<Reserva> CrearReserva(Reserva reserva);

    /// <summary>
    /// Bloquea la fila del recurso hasta que termine la transacción actual. Serializa las reservas
    /// simultáneas del mismo recurso (RG-04): la segunda espera y ya ve la primera al validar RN-01.
    /// Debe llamarse dentro de ITransaccionDa.Ejecutar.
    /// </summary>
    Task BloquearRecurso(int idRecurso);

    /// <summary>Reservas Aprobadas o EnUso del recurso que empiezan ese día (las que pueden causar un solapamiento, RN-01).</summary>
    Task<List<Reserva>> ListarBloqueantesDelDia(int idRecurso, DateTime dia);

    /// <summary>Cuenta las reservas activas (Pendiente, Aprobada o EnUso) del usuario cuyo inicio cae en [desde, hasta).</summary>
    Task<int> ContarActivas(int idUsuario, DateTime desde, DateTime hasta);

    /// <summary>
    /// Cambia el estado con control de concurrencia optimista. Si se pasa la versión esperada y la reserva
    /// cambió mientras tanto, lanza ConflictoException (409). Devuelve null si la reserva no existe.
    /// </summary>
    Task<Reserva?> ActualizarEstado(int idReserva, EstadoReserva nuevoEstado, byte[]? versionEsperada);
}
