using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace SistemasReserva.Web.Servicios;

public static class ModelStateExtensiones
{
    /// <summary>Copia los errores de un ProblemDetails del API al ModelState para mostrarlos en el formulario.</summary>
    public static void AgregarErroresApi(this ModelStateDictionary modelState, ApiException ex)
    {
        if (ex.Problema.Errors is { Count: > 0 } errores)
        {
            foreach (var (campo, mensajes) in errores)
                foreach (var mensaje in mensajes)
                    modelState.AddModelError(campo, mensaje);
            return;
        }

        modelState.AddModelError(string.Empty, ex.Message);
    }
}
