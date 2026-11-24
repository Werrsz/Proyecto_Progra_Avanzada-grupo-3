using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using SistemasReserva.Web.Servicios;

namespace SistemasReserva.Web.Filtros;

/// <summary>Si el API rechaza el token (401), cierra la sesión local y manda al login.</summary>
public class FiltroSesionExpirada : IAsyncExceptionFilter
{
    public async Task OnExceptionAsync(ExceptionContext context)
    {
        if (context.Exception is not SesionExpiradaException) return;

        await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        var retorno = context.HttpContext.Request.Path + context.HttpContext.Request.QueryString;
        context.Result = new RedirectToActionResult("Login", "Cuenta", new { returnUrl = retorno, expirada = true });
        context.ExceptionHandled = true;
    }
}
