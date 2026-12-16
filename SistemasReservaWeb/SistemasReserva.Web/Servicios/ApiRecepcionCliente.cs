using SistemasReserva.Web.Models.Api;

namespace SistemasReserva.Web.Servicios;

public interface IApiRecepcionCliente
{
    Task<PaginaApi<ReservaApi>> ListarPendientesDeEntrega(string? buscar, int pagina);
    Task<PaginaApi<ReservaApi>> ListarPendientesDeDevolucion(string? buscar, int pagina);
    Task<RegistroUsoApi> RegistrarEntrega(int idReserva);
    Task<RegistroUsoApi> RegistrarDevolucion(int idReserva, EstadoDevolucion estado, string? observacion);
}

/// <summary>Cliente tipado de Recepción (entrega y devolución). TokenJwtHandler le agrega el Bearer a cada petición.</summary>
public class ApiRecepcionCliente(HttpClient http) : ApiClienteBase(http), IApiRecepcionCliente
{
    private const string Ruta = "api/recepcion";
    public const int TamanoPagina = 10;

    public Task<PaginaApi<ReservaApi>> ListarPendientesDeEntrega(string? buscar, int pagina) =>
        GetAsync<PaginaApi<ReservaApi>>($"{Ruta}/entregas?{Consulta(buscar, pagina)}");

    public Task<PaginaApi<ReservaApi>> ListarPendientesDeDevolucion(string? buscar, int pagina) =>
        GetAsync<PaginaApi<ReservaApi>>($"{Ruta}/devoluciones?{Consulta(buscar, pagina)}");

    public Task<RegistroUsoApi> RegistrarEntrega(int idReserva) =>
        PostAsync<RegistroUsoApi>($"{Ruta}/reservas/{idReserva}/entrega", new { });

    public Task<RegistroUsoApi> RegistrarDevolucion(int idReserva, EstadoDevolucion estado, string? observacion) =>
        PostAsync<RegistroUsoApi>($"{Ruta}/reservas/{idReserva}/devolucion", new { estado, observacion });

    private static string Consulta(string? buscar, int pagina)
    {
        var partes = new List<string> { $"pagina={pagina}", $"tamano={TamanoPagina}" };
        if (!string.IsNullOrWhiteSpace(buscar)) partes.Add($"buscar={Uri.EscapeDataString(buscar.Trim())}");
        return string.Join('&', partes);
    }
}
