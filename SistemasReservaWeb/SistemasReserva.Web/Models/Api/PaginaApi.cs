namespace SistemasReserva.Web.Models.Api;

/// <summary>Copia del contrato de paginación del API (PaginaDto).</summary>
public record PaginaApi<T>(List<T> Elementos, int Total, int Pagina, int Tamano, int TotalPaginas);