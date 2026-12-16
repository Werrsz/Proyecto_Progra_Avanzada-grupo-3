using Abstracciones.Enums;
using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.DA.IReservaConsultaDA;

public record ReservaConsulta(
    int? IdSolicitante,
    int? IdAprobador,
    int? ExcluirSolicitante,
    EstadoReserva? Estado,
    string? Buscar,
    bool Ascendente,
    int Pagina,
    int Tamano);

public interface IReservaConsultaDa
{
    /// <summary>Lista reservas con filtros y paginación. Devuelve la página y el total de coincidencias.</summary>
    Task<(List<Reserva> Elementos, int Total)> Listar(ReservaConsulta consulta);

    /// <summary>Historial de reservas Completada y NoShow (con Recurso) para entrenar el modelo ML.NET (HU-18).</summary>
    Task<List<Reserva>> ListarHistorialParaMl();

    /// <summary>Reservas Aprobada o EnUso de un recurso que se solapan con [desde, hastaExclusivo) (HU-19).</summary>
    Task<List<Reserva>> ListarOcupadasEnRango(int idRecurso, DateTime desde, DateTime hastaExclusivo);
}