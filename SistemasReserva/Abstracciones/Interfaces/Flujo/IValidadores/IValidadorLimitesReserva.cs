using Abstracciones.Enums;

namespace Abstracciones.Interfaces.Flujo.IValidadores;

/// <summary>
/// RN-03: límite de reservas activas por usuario y por semana, y duración máxima según el tipo de recurso.
/// Ambos valores salen de la configuración (RG-03), no del código.
/// </summary>
public interface IValidadorLimitesReserva
{
    /// <summary>Lanza ReglaNegocioException("RN-03") si se excede la duración o el límite semanal.</summary>
    Task Validar(int idUsuario, TipoRecurso tipo, DateTime inicio, DateTime fin);
}
