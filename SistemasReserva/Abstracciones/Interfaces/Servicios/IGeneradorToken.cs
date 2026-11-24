using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.Servicios;

/// <summary>Genera el JWT de un usuario autenticado. La implementación vive en el API.</summary>
public interface IGeneradorToken
{
    TokenGenerado Generar(Usuario usuario);
}
