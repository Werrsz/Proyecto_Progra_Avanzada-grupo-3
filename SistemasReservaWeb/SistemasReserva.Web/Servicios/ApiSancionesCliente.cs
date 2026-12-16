using SistemasReserva.Web.Models.Api;

namespace SistemasReserva.Web.Servicios;

public interface IApiSancionesCliente
{
    Task<PaginaApi<SancionApi>> Listar(EstadoSancion? estado, int pagina);
    Task<List<RegistroRevisionApi>> ListarRegistrosParaRevision();
    Task<SancionApi> CrearManual(int idRegistro, string motivo, int duracionDias);
    Task<SancionApi> Levantar(int idSancion);
}

/// <summary>Cliente tipado de sanciones (HU-14 y HU-15). TokenJwtHandler le agrega el Bearer a cada petición.</summary>
public class ApiSancionesCliente(HttpClient http) : ApiClienteBase(http), IApiSancionesCliente
{
    private const string Ruta = "api/sancion";
    public const int TamanoPagina = 10;

    public Task<PaginaApi<SancionApi>> Listar(EstadoSancion? estado, int pagina)
    {
        var consulta = $"pagina={pagina}&tamano={TamanoPagina}";
        if (estado is { } e) consulta += $"&estado={e}";
        return GetAsync<PaginaApi<SancionApi>>($"{Ruta}?{consulta}");
    }

    public Task<List<RegistroRevisionApi>> ListarRegistrosParaRevision() =>
        GetAsync<List<RegistroRevisionApi>>($"{Ruta}/registros-para-revision");

    public Task<SancionApi> CrearManual(int idRegistro, string motivo, int duracionDias) =>
        PostAsync<SancionApi>(Ruta, new { idRegistro, motivo, duracionDias });

    public Task<SancionApi> Levantar(int idSancion) =>
        PostAsync<SancionApi>($"{Ruta}/{idSancion}/levantar", new { });
}
