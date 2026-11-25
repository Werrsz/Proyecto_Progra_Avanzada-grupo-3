using SistemasReserva.Web.Models.Api;

namespace SistemasReserva.Web.Servicios;

public interface IApiReservasCliente
{
    Task<ReservaApi> Crear(object reserva);
    Task<ReservaApi> Obtener(int idReserva);
    Task<ReservaApi> Aprobar(int idReserva, string? comentario);
    Task<ReservaApi> Rechazar(int idReserva, string? comentario);
    Task<ReservaApi> Cancelar(int idReserva);
}

/// <summary>Cliente tipado de reservas. TokenJwtHandler le agrega el Bearer a cada petición.</summary>
public class ApiReservasCliente(HttpClient http) : ApiClienteBase(http), IApiReservasCliente
{
    private const string Ruta = "api/reserva";

    public Task<ReservaApi> Crear(object reserva) => PostAsync<ReservaApi>(Ruta, reserva);

    public Task<ReservaApi> Obtener(int idReserva) => GetAsync<ReservaApi>($"{Ruta}/{idReserva}");

    public Task<ReservaApi> Aprobar(int idReserva, string? comentario) =>
        PostAsync<ReservaApi>($"{Ruta}/{idReserva}/aprobar", new { Comentario = comentario });

    public Task<ReservaApi> Rechazar(int idReserva, string? comentario) =>
        PostAsync<ReservaApi>($"{Ruta}/{idReserva}/rechazar", new { Comentario = comentario });

    public Task<ReservaApi> Cancelar(int idReserva) =>
        PostAsync<ReservaApi>($"{Ruta}/{idReserva}/cancelar", new { });
}