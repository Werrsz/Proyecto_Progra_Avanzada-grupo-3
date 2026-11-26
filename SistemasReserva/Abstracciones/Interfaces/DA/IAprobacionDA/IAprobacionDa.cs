using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.DA.IAprobacionDA;

/// <summary>Las decisiones de aprobación son un registro: solo se insertan y se consultan.</summary>
public interface IAprobacionDa
{
    Task<Aprobacion> Registrar(Aprobacion aprobacion);

    /// <summary>Decisiones de la reserva en orden cronológico, con el aprobador incluido.</summary>
    Task<List<Aprobacion>> ListarPorReserva(int idReserva);
}