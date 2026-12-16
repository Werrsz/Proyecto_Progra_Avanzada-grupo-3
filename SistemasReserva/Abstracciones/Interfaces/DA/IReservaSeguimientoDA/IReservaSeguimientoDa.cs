namespace Abstracciones.Interfaces.DA.IReservaSeguimientoDA;

/// <summary>
/// Consultas de seguimiento de reservas: las que usa la tarea en segundo plano (RN-05 y RN-08) y la que
/// necesita la confirmación al desactivar un recurso (RN-09). Devuelven solo ids para que cada reserva
/// se procese después con su propia lectura y su propia transacción.
/// </summary>
public interface IReservaSeguimientoDa
{
    /// <summary>Ids de reservas Aprobadas cuyo inicio es anterior al límite indicado (se les venció el plazo de entrega).</summary>
    Task<List<int>> ListarAprobadasConInicioAnteriorA(DateTime limite);

    /// <summary>Ids de reservas Pendientes cuyo inicio ya llegó (iguales o anteriores a "ahora").</summary>
    Task<List<int>> ListarPendientesConInicioHasta(DateTime ahora);

    /// <summary>Cuenta las reservas Pendientes o Aprobadas del recurso que todavía no empiezan (activas futuras, RN-09).</summary>
    Task<int> ContarActivasFuturasDeRecurso(int idRecurso, DateTime desde);
}
