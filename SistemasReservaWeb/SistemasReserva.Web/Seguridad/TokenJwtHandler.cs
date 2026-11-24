using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication;

namespace SistemasReserva.Web.Seguridad;

/// <summary>
/// Agrega el JWT del usuario a cada petición hacia el API. El token se guarda dentro de la cookie de
/// autenticación (HttpOnly, cifrada por Data Protection), así que JavaScript en el navegador nunca lo ve.
/// </summary>
public class TokenJwtHandler(IHttpContextAccessor httpContextAccessor) : DelegatingHandler
{
    public const string NombreToken = "access_token";

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var contexto = httpContextAccessor.HttpContext;
        if (contexto is not null)
        {
            var token = await contexto.GetTokenAsync(NombreToken);
            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
