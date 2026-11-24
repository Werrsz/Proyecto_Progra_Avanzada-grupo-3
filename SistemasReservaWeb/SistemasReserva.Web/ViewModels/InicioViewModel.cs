using SistemasReserva.Web.Models.Api;

namespace SistemasReserva.Web.ViewModels;

public class InicioViewModel
{
    public int TotalRecursos { get; init; }
    public int Activos { get; init; }
    public int ConAprobacion { get; init; }
    public int CapacidadTotal { get; init; }
    public List<(TipoRecurso Tipo, int Cantidad)> PorTipo { get; init; } = [];
    public List<(RecursoApi Recurso, BloqueoApi Bloqueo)> ProximosBloqueos { get; init; } = [];
}
