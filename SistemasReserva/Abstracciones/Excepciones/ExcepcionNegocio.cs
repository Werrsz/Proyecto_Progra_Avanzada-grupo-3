namespace Abstracciones.Excepciones;

/// <summary>
/// Base de la jerarquía de excepciones propias. Flujo las lanza sin conocer HTTP;
/// el manejador global del API las traduce a ProblemDetails con el código de estado que corresponde.
/// </summary>
public abstract class ExcepcionNegocio(string mensaje) : Exception(mensaje);

/// <summary>El recurso solicitado no existe (404).</summary>
public class NoEncontradoException(string mensaje) : ExcepcionNegocio(mensaje);

/// <summary>La operación choca con el estado actual de los datos, por ejemplo un duplicado (409).</summary>
public class ConflictoException(string mensaje) : ExcepcionNegocio(mensaje);

/// <summary>Una regla de negocio rechazó la operación (400). Incluye el código de la regla, p. ej. "RN-02".</summary>
public class ReglaNegocioException(string codigoRegla, string mensaje) : ExcepcionNegocio(mensaje)
{
    public string CodigoRegla { get; } = codigoRegla;
}

/// <summary>Correo o contraseña incorrectos (401).</summary>
public class CredencialesInvalidasException() : ExcepcionNegocio("Correo o contraseña incorrectos.");

/// <summary>El usuario está identificado pero no puede realizar la operación (403).</summary>
public class AccesoDenegadoException(string mensaje) : ExcepcionNegocio(mensaje);
