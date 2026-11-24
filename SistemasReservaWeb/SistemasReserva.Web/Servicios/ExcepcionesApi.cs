using SistemasReserva.Web.Models.Api;

namespace SistemasReserva.Web.Servicios;

/// <summary>El API respondió con un error de negocio o validación; trae el ProblemDetails para mostrarlo.</summary>
public class ApiException(ProblemaApi problema) : Exception(problema.Detail ?? problema.Title ?? "Error del API")
{
    public ProblemaApi Problema { get; } = problema;
}

/// <summary>El API respondió 401: el token venció o no es válido. El filtro FiltroSesionExpirada cierra la sesión.</summary>
public class SesionExpiradaException() : Exception("La sesión expiró.");
