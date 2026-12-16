using System.Net;
using System.Net.Http.Json;
using SistemasReserva.Web.Models.Api;

namespace SistemasReserva.Web.Servicios;

/// <summary>Lógica común de los clientes tipados: serialización y traducción de errores HTTP a excepciones.</summary>
public abstract class ApiClienteBase(HttpClient http)
{
    protected Task<T> GetAsync<T>(string ruta) => EnviarAsync<T>(new HttpRequestMessage(HttpMethod.Get, ruta));

    protected Task<T> PostAsync<T>(string ruta, object cuerpo) =>
        EnviarAsync<T>(new HttpRequestMessage(HttpMethod.Post, ruta) { Content = JsonContent.Create(cuerpo, options: ApiJson.Opciones) });

    protected Task<T> PutAsync<T>(string ruta, object cuerpo) =>
        EnviarAsync<T>(new HttpRequestMessage(HttpMethod.Put, ruta) { Content = JsonContent.Create(cuerpo, options: ApiJson.Opciones) });

    protected async Task DeleteAsync(string ruta)
    {
        using var respuesta = await http.SendAsync(new HttpRequestMessage(HttpMethod.Delete, ruta));
        await VerificarAsync(respuesta);
    }

    protected async Task<ArchivoApi> DescargarAsync(string ruta)
    {
        using var respuesta = await http.SendAsync(new HttpRequestMessage(HttpMethod.Get, ruta));
        await VerificarAsync(respuesta);
        var nombre = respuesta.Content.Headers.ContentDisposition?.FileNameStar
                     ?? respuesta.Content.Headers.ContentDisposition?.FileName?.Trim('"')
                     ?? "reporte.csv";
        var bytes = await respuesta.Content.ReadAsByteArrayAsync();
        return new ArchivoApi(nombre, bytes);
    }

    private async Task<T> EnviarAsync<T>(HttpRequestMessage peticion)
    {
        using var respuesta = await http.SendAsync(peticion);
        await VerificarAsync(respuesta);
        return (await respuesta.Content.ReadFromJsonAsync<T>(ApiJson.Opciones))!;
    }

    private static async Task VerificarAsync(HttpResponseMessage respuesta)
    {
        if (respuesta.IsSuccessStatusCode) return;
        if (respuesta.StatusCode == HttpStatusCode.Unauthorized && respuesta.RequestMessage?.Headers.Authorization is not null)
            throw new SesionExpiradaException();

        var cuerpo = await respuesta.Content.ReadAsStringAsync();
        var problema = ProblemaApi.Desde(cuerpo, (int)respuesta.StatusCode);
        if (respuesta.StatusCode == HttpStatusCode.Forbidden)
            problema.Detail ??= "No tiene permisos para realizar esta acción.";
        throw new ApiException(problema);
    }
}
