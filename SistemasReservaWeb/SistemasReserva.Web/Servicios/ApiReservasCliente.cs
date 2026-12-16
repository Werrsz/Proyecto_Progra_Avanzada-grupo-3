using SistemasReserva.Web.Models.Api;

namespace SistemasReserva.Web.Servicios;

public interface IApiReservasCliente
{
    Task<ReservaApi> Crear(object reserva);
    Task<ReservaApi> Obtener(int idReserva);
    Task<ReservaApi> Aprobar(int idReserva, string? comentario);
    Task<ReservaApi> Rechazar(int idReserva, string? comentario);
    Task<ReservaApi> Cancelar(int idReserva);
    Task<PaginaApi<ReservaApi>> ListarMias(EstadoReserva? estado, string? buscar, string? orden, int pagina);
    Task<PaginaApi<ReservaApi>> ListarPendientes(string? buscar, int pagina);
    Task<RiesgoNoShowApi> ObtenerRiesgoNoShow(int idReserva);
}

/// <summary>Cliente tipado de reservas. TokenJwtHandler le agrega el Bearer a cada petición.</summary>
public class ApiReservasCliente(HttpClient http) : ApiClienteBase(http), IApiReservasCliente
{
    private const string Ruta = "api/reserva";
    public const int TamanoPagina = 10;

    public Task<ReservaApi> Crear(object reserva) => PostAsync<ReservaApi>(Ruta, reserva);

    public Task<ReservaApi> Obtener(int idReserva) => GetAsync<ReservaApi>($"{Ruta}/{idReserva}");

    public Task<ReservaApi> Aprobar(int idReserva, string? comentario) =>
        PostAsync<ReservaApi>($"{Ruta}/{idReserva}/aprobar", new { Comentario = comentario });

    public Task<ReservaApi> Rechazar(int idReserva, string? comentario) =>
        PostAsync<ReservaApi>($"{Ruta}/{idReserva}/rechazar", new { Comentario = comentario });

    public Task<ReservaApi> Cancelar(int idReserva) =>
        PostAsync<ReservaApi>($"{Ruta}/{idReserva}/cancelar", new { });

    public Task<PaginaApi<ReservaApi>> ListarMias(EstadoReserva? estado, string? buscar, string? orden, int pagina) =>
        GetAsync<PaginaApi<ReservaApi>>($"{Ruta}/mias?{Consulta(estado, buscar, orden, pagina)}");

    public Task<PaginaApi<ReservaApi>> ListarPendientes(string? buscar, int pagina) =>
        GetAsync<PaginaApi<ReservaApi>>($"{Ruta}/pendientes?{Consulta(null, buscar, null, pagina)}");

    public Task<RiesgoNoShowApi> ObtenerRiesgoNoShow(int idReserva) =>
        GetAsync<RiesgoNoShowApi>($"{Ruta}/{idReserva}/riesgo-noshow");

    private static string Consulta(EstadoReserva? estado, string? buscar, string? orden, int pagina)
    {
        var partes = new List<string> { $"pagina={pagina}", $"tamano={TamanoPagina}" };
        if (estado is not null) partes.Add($"estado={estado}");
        if (!string.IsNullOrWhiteSpace(buscar)) partes.Add($"buscar={Uri.EscapeDataString(buscar.Trim())}");
        if (!string.IsNullOrWhiteSpace(orden)) partes.Add($"orden={orden}");
        return string.Join('&', partes);
    }
}