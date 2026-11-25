namespace Abstracciones.Interfaces.DA.ITransaccionDA;

/// <summary>
/// Permite que Flujo agrupe varias operaciones de DA en una sola transacción (todo o nada)
/// sin conocer Entity Framework ni el DbContext.
/// </summary>
public interface ITransaccionDa
{
    /// <summary>Ejecuta la operación dentro de una transacción. Si lanza una excepción, todo se revierte.</summary>
    Task<T> Ejecutar<T>(Func<Task<T>> operacion);
}
