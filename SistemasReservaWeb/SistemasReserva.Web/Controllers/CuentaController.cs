using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemasReserva.Web.Seguridad;
using SistemasReserva.Web.Servicios;
using SistemasReserva.Web.ViewModels;

namespace SistemasReserva.Web.Controllers;

public class CuentaController(IApiAutenticacionCliente autenticacion) : Controller
{
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null, bool expirada = false)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        if (expirada) TempData["Error"] = "Su sesión expiró. Inicie sesión de nuevo.";
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginViewModel modelo)
    {
        if (!ModelState.IsValid) return View(modelo);

        try
        {
            var sesion = await autenticacion.IniciarSesion(modelo.Correo, modelo.Contrasena);

            var identidad = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, sesion.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name, sesion.Nombre),
                new Claim(ClaimTypes.Email, sesion.Correo),
                new Claim(ClaimTypes.Role, sesion.Rol)
            ], CookieAuthenticationDefaults.AuthenticationScheme);

            var propiedades = new AuthenticationProperties
            {
                // La cookie vence junto con el JWT para no quedar con una sesión local sin token válido.
                ExpiresUtc = sesion.ExpiraUtc,
                IsPersistent = false
            };
            propiedades.StoreTokens([new AuthenticationToken { Name = TokenJwtHandler.NombreToken, Value = sesion.Token }]);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identidad), propiedades);

            // Post-Redirect-Get; Url.IsLocalUrl evita redirecciones abiertas a otros sitios.
            if (!string.IsNullOrEmpty(modelo.ReturnUrl) && Url.IsLocalUrl(modelo.ReturnUrl))
                return LocalRedirect(modelo.ReturnUrl);
            return RedirectToAction("Index", "Home");
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(modelo);
        }
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccesoDenegado() => View();
}
