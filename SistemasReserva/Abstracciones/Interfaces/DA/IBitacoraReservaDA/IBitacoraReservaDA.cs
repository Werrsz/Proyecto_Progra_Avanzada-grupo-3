using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.DA.IBitacoraReservaDA;

/// <summary>
/// La bitácora es inmutable (RG-02): a propósito solo hay operaciones para registrar y consultar.
/// No existen métodos para modificar ni eliminar.
/// </summary>
public interface IBitacoraReservaDa
{
    Task<BitacoraReserva> Registrar(BitacoraReserva registro);

    /// <summary>Historial de la reserva en orden cronológico, con el usuario incluido.</summary>
    Task<List<BitacoraReserva>> ListarPorReserva(int idReserva);
}
