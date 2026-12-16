namespace Abstracciones.Interfaces.Flujo.ITareaSancionesFlujo;

/// <summary>
/// Reglas de sanciones que se ejecutan por tiempo (RN-06, HU-14). Igual que ITareaReservasFlujo: el BackgroundService pide los ids
/// candidatos y procesa cada uno en un alcance propio. Todas las operaciones son idempotentes.
/// </summary>
public interface ITareaSancionesFlujo
{
    /// <summary>Ids de usuarios que acumulan N ausencias en los últimos D días y no tienen una sanción activa.</summary>
    Task<List<int>> ObtenerUsuariosConAusencias();

    /// <summary>RN-06: crea la sanción automática si el usuario cumple N ausencias en D días y no tiene una activa. Devuelve true si la creó.</summary>
    Task<bool> CrearSancionAutomatica(int idUsuario);

    /// <summary>Ids de sanciones activas que ya llegaron a su fecha de fin.</summary>
    Task<List<int>> ObtenerSancionesVencidas();

    /// <summary>Marca la sanción como inactiva al cumplirse su fecha de fin. Devuelve true si la cambió.</summary>
    Task<bool> VencerSancion(int idSancion);
}
