using System.Text.RegularExpressions;

namespace SistemasReserva.API.Rutas;

/// <summary>
/// Restricción de ruta personalizada (Sec. 5 Sem. 5): valida que el parámetro tenga formato de código de recurso
/// (ej. SALA-101, LAB-INF1, AUD-001).
/// </summary>
public sealed partial class CodigoRecursoConstraint : IRouteConstraint
{
    public bool Match(
        HttpContext? httpContext,
        IRouter? route,
        string routeKey,
        RouteValueDictionary values,
        RouteDirection routeDirection)
    {
        if (!values.TryGetValue(routeKey, out var valor) || valor is null)
            return false;

        var texto = Convert.ToString(valor);
        return !string.IsNullOrWhiteSpace(texto) && PatronCodigo().IsMatch(texto);
    }

    [GeneratedRegex("^[A-Za-z]{2,6}-[A-Za-z0-9]{2,8}$")]
    private static partial Regex PatronCodigo();
}
