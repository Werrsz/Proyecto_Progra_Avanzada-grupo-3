using Abstracciones.Interfaces.DA.ITransaccionDA;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Implementaciones.TransaccionDa;

public class TransaccionDa(ContextoDb contexto) : ITransaccionDa
{
    public async Task<T> Ejecutar<T>(Func<Task<T>> operacion)
    {
        // Si ya hay una transacción abierta, la operación se une a ella.
        if (contexto.Database.CurrentTransaction is not null)
            return await operacion();

        // Si la operación lanza una excepción, al salir del using la transacción se revierte sola.
        await using var transaccion = await contexto.Database.BeginTransactionAsync();
        var resultado = await operacion();
        await transaccion.CommitAsync();
        return resultado;
    }
}
