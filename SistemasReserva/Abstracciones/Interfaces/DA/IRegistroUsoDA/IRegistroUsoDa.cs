using Abstracciones.Enums;
using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.DA.IRegistroUsoDA;

/// <summary>El registro de uso solo se crea, se completa con la devolución y se consulta: no se borra.</summary>
public interface IRegistroUsoDa
{
    Task<RegistroDeUso> Registrar(RegistroDeUso registro);

    /// <summary>Registro de la reserva con el usuario de Recepción incluido, o null si aún no se entregó.</summary>
    Task<RegistroDeUso?> ObtenerPorReserva(int idReserva);

    /// <summary>Registro por id con su reserva asociada, o null si no existe.</summary>
    Task<RegistroDeUso?> ObtenerPorId(int idRegistro);

    /// <summary>Registros marcados para revisión (Dañado/Incompleto) que todavía no tienen sanción asociada.</summary>
    Task<List<RegistroDeUso>> ListarParaRevision();

    /// <summary>Completa el registro con la devolución. Devuelve null si el registro no existe.</summary>
    Task<RegistroDeUso?> RegistrarDevolucion(
        int idRegistro, DateTime devolucion, EstadoDevolucion estado, string? observacion, bool requiereRevision);
}
