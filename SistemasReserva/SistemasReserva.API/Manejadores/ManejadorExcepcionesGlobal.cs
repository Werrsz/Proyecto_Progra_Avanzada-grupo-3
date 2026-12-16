using Abstracciones.Excepciones;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace SistemasReserva.API.Manejadores;

/// <summary>
/// Traduce la jerarquía de excepciones propias a respuestas ProblemDetails (application/problem+json).
/// Cualquier otra excepción se registra y se responde como 500 sin exponer detalles internos.
/// </summary>
public class ManejadorExcepcionesGlobal(IProblemDetailsService problemDetails, ILogger<ManejadorExcepcionesGlobal> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (estado, titulo) = exception switch
        {
            NoEncontradoException => (StatusCodes.Status404NotFound, "Recurso no encontrado"),
            ConflictoException => (StatusCodes.Status409Conflict, "Conflicto con el estado actual"),
            ReglaNegocioException => (StatusCodes.Status400BadRequest, "Regla de negocio incumplida"),
            CredencialesInvalidasException => (StatusCodes.Status401Unauthorized, "Credenciales inválidas"),
            AccesoDenegadoException => (StatusCodes.Status403Forbidden, "Acceso denegado"),
            _ => (StatusCodes.Status500InternalServerError, "Error interno del servidor")
        };

        if (estado == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Error no controlado en {Ruta}", httpContext.Request.Path);

        var detalle = new ProblemDetails
        {
            Status = estado,
            Title = titulo,
            Detail = exception is ExcepcionNegocio ? exception.Message : "Ocurrió un error inesperado.",
            Instance = httpContext.Request.Path
        };
        if (exception is ReglaNegocioException regla)
            detalle.Extensions["regla"] = regla.CodigoRegla;
        if (exception is ConfirmacionRequeridaException confirmacion)
        {
            detalle.Extensions["requiereConfirmacion"] = true;
            detalle.Extensions["reservasAfectadas"] = confirmacion.ReservasAfectadas;
        }

        httpContext.Response.StatusCode = estado;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = detalle,
            Exception = exception
        });
    }
}
