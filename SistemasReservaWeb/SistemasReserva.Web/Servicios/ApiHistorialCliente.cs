using SistemasReserva.Web.Models.Api;

namespace SistemasReserva.Web.Servicios;

public interface IApiHistorialCliente
{
    Task<HistorialReservaApi> ObtenerHistorial(int idReserva);
    Task<RegistroUsoApi> ObtenerUso(int idReserva);
}

/// <summary>Cliente tipado del historial de una reserva (bitácora y aprobaciones) y de su registro de uso.</summary>
public class ApiHistorialCliente(HttpClient http) : ApiClienteBase(http), IApiHistorialCliente
{
    public Task<HistorialReservaApi> ObtenerHistorial(int idReserva) =>
        GetAsync<HistorialReservaApi>($"api/reserva/{idReserva}/historial");

    public Task<RegistroUsoApi> ObtenerUso(int idReserva) =>
        GetAsync<RegistroUsoApi>($"api/recepcion/reservas/{idReserva}/uso");
}
