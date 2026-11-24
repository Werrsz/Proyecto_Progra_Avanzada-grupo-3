using SistemasReserva.Web.Models.Api;

namespace SistemasReserva.Web.Servicios;

public interface IApiAutenticacionCliente
{
    Task<SesionApi> IniciarSesion(string correo, string contrasena);
}

/// <summary>Cliente tipado para el login. No usa TokenJwtHandler porque todavía no hay token.</summary>
public class ApiAutenticacionCliente(HttpClient http) : ApiClienteBase(http), IApiAutenticacionCliente
{
    public Task<SesionApi> IniciarSesion(string correo, string contrasena) =>
        PostAsync<SesionApi>("api/autenticacion/login", new { correo, contrasena });
}
