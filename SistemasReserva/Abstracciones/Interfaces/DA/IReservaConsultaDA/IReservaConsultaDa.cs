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
}