using System.Security.Cryptography;
using System.Text.Json;
using Abstracciones.DTOs.Reserva;
using Microsoft.AspNetCore.Http.Headers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;

namespace SistemasReserva.API.Http;

/// <summary>
/// HTTP avanzado para las respuestas de lectura: ETag con 304 Not Modified y cabeceras de paginación explícitas.
/// Es un detalle de HTTP, por eso vive en el API y no en Flujo.
/// </summary>
public static class RespuestasHttp
{
    public const string TotalCount = "X-Total-Count";
    public const string Page = "X-Page";
    public const string PageSize = "X-Page-Size";
    public const string TotalPages = "X-Total-Pages";

    /// <summary>
    /// Responde 200 con el cuerpo y un ETag calculado a partir de su contenido. Si el cliente ya tiene esa versión
    /// (If-None-Match) responde 304 sin cuerpo y le ahorra la transferencia.
    /// </summary>
    public static ActionResult OkConEtag<T>(this ControllerBase controlador, T cuerpo)
    {
        var etag = CalcularEtag(controlador.HttpContext, cuerpo);
        var respuesta = controlador.Response;

        respuesta.Headers.ETag = etag.ToString();

        // La respuesta depende de quién pregunta (token) y no se puede guardar en cachés compartidas.
        // "no-cache" no prohíbe guardarla: obliga a revalidar con If-None-Match antes de usarla.
        respuesta.Headers.CacheControl = "private, no-cache";
        respuesta.Headers.Vary = HeaderNames.Authorization;

        return CoincideConLaVersionDelCliente(controlador.Request, etag)
            ? controlador.StatusCode(StatusCodes.Status304NotModified)
            : controlador.Ok(cuerpo);
    }

    /// <summary>
    /// Igual que <see cref="OkConEtag{T}"/> para una lista paginada, y además agrega las cabeceras X-Total-Count, X-Page,
    /// X-Page-Size y X-Total-Pages. Así el cliente pagina sin tener que leer el cuerpo (también viajan en el 304).
    /// </summary>
    public static ActionResult OkPaginado<T>(this ControllerBase controlador, PaginaDto<T> pagina)
    {
        var cabeceras = controlador.Response.Headers;
        cabeceras[TotalCount] = pagina.Total.ToString();
        cabeceras[Page] = pagina.Pagina.ToString();
        cabeceras[PageSize] = pagina.Tamano.ToString();
        cabeceras[TotalPages] = pagina.TotalPaginas.ToString();

        return controlador.OkConEtag(pagina);
    }

    /// <summary>ETag fuerte: huella SHA-256 del JSON que se enviaría. Mismo contenido, mismo ETag.</summary>
    private static EntityTagHeaderValue CalcularEtag<T>(HttpContext contexto, T cuerpo)
    {
        // Se serializa con las mismas opciones que usa MVC (por ejemplo, enums como texto): el ETag refleja lo que viaja.
        var opciones = contexto.RequestServices.GetRequiredService<IOptions<Microsoft.AspNetCore.Mvc.JsonOptions>>().Value.JsonSerializerOptions;
        var huella = SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(cuerpo, opciones));
        return new EntityTagHeaderValue($"\"{Convert.ToHexString(huella)[..32]}\"");
    }

    /// <summary>If-None-Match puede traer varias versiones o "*". Se compara de forma débil, como indica RFC 9110 para GET.</summary>
    private static bool CoincideConLaVersionDelCliente(HttpRequest peticion, EntityTagHeaderValue etag)
    {
        var enviados = new RequestHeaders(peticion.Headers).IfNoneMatch;
        if (enviados is null || enviados.Count == 0) return false;

        return enviados.Any(e => e.Equals(EntityTagHeaderValue.Any) || e.Compare(etag, useStrongComparison: false));
    }
}
