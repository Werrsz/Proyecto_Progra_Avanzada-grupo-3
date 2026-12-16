using SistemasReserva.Web.Models.Api;

namespace SistemasReserva.Web.Servicios;

public interface IApiReportesCliente
{
    Task<ArchivoApi> Descargar(string reporte, DateOnly? desde, DateOnly? hasta);
}

/// <summary>Cliente tipado de los reportes CSV (HU-17).</summary>
public class ApiReportesCliente(HttpClient http) : ApiClienteBase(http), IApiReportesCliente
{
    public Task<ArchivoApi> Descargar(string reporte, DateOnly? desde, DateOnly? hasta)
    {
        var partes = new List<string>();
        if (desde is { } d) partes.Add($"desde={d:yyyy-MM-dd}");
        if (hasta is { } h) partes.Add($"hasta={h:yyyy-MM-dd}");
        var consulta = partes.Count == 0 ? string.Empty : "?" + string.Join('&', partes);

        return DescargarAsync($"api/reporte/{reporte}{consulta}");
    }
}
