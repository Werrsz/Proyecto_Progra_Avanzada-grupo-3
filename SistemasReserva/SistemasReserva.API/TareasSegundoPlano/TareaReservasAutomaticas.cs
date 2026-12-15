using Abstracciones.Interfaces.Flujo.ITareaReservasFlujo;
using Abstracciones.Opciones;
using Microsoft.Extensions.Options;

namespace SistemasReserva.API.TareasSegundoPlano;

/// <summary>
/// Tarea en segundo plano de reservas: cada cierto tiempo aplica RN-05 (Aprobadas sin entrega pasan a NoShow) y
/// RN-08 (Pendientes cuya hora de inicio llegó pasan a Cancelada con "Expirada sin resolver").
/// Este servicio solo programa y coordina; las reglas viven en <see cref="ITareaReservasFlujo"/>.
/// </summary>
/// <remarks>
/// Un BackgroundService es Singleton y el DbContext es Scoped, por eso no se inyecta Flujo directamente: se crea un
/// alcance (scope) para listar los candidatos y uno más por cada reserva. Así cada reserva tiene su propio DbContext y
/// su propia transacción, y el fallo de una (por ejemplo, un conflicto de concurrencia) no contamina a las demás.
/// </remarks>
public class TareaReservasAutomaticas(
    IServiceScopeFactory fabricaAlcances,
    IOptions<TareaReservasOpciones> opciones,
    ILogger<TareaReservasAutomaticas> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken tokenParada)
    {
        var configuracion = opciones.Value;
        if (!configuracion.Habilitada)
        {
            logger.LogInformation("La tarea automática de reservas está deshabilitada (TareaReservas:Habilitada).");
            return;
        }

        logger.LogInformation("Tarea automática de reservas iniciada. Se ejecuta cada {Segundos} segundos.", configuracion.IntervaloSegundos);

        using var temporizador = new PeriodicTimer(TimeSpan.FromSeconds(configuracion.IntervaloSegundos));
        try
        {
            // Primero se ejecuta un ciclo al arrancar y después uno por cada tick del temporizador.
            do
            {
                await EjecutarCiclo(tokenParada);
            }
            while (await temporizador.WaitForNextTickAsync(tokenParada));
        }
        catch (OperationCanceledException) when (tokenParada.IsCancellationRequested)
        {
            // Apagado normal de la aplicación.
        }
    }

    /// <summary>Un ciclo completo. Cualquier error se registra y no detiene la tarea: se reintenta en el siguiente ciclo.</summary>
    public async Task EjecutarCiclo(CancellationToken tokenParada)
    {
        try
        {
            await Procesar("NoShow (RN-05)", f => f.ObtenerReservasSinEntrega(), (f, id) => f.MarcarNoShow(id), tokenParada);
            await Procesar("Expirar pendientes (RN-08)", f => f.ObtenerPendientesVencidas(), (f, id) => f.ExpirarPendiente(id), tokenParada);
        }
        catch (OperationCanceledException) when (tokenParada.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Falló un ciclo de la tarea automática de reservas. Se reintentará en el siguiente.");
        }
    }

    private async Task Procesar(
        string nombre,
        Func<ITareaReservasFlujo, Task<List<int>>> obtenerCandidatas,
        Func<ITareaReservasFlujo, int, Task<bool>> procesar,
        CancellationToken tokenParada)
    {
        List<int> ids;
        await using (var alcance = fabricaAlcances.CreateAsyncScope())
            ids = await obtenerCandidatas(alcance.ServiceProvider.GetRequiredService<ITareaReservasFlujo>());

        var actualizadas = 0;
        foreach (var id in ids)
        {
            tokenParada.ThrowIfCancellationRequested();

            try
            {
                await using var alcance = fabricaAlcances.CreateAsyncScope();
                if (await procesar(alcance.ServiceProvider.GetRequiredService<ITareaReservasFlujo>(), id))
                    actualizadas++;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "No se pudo procesar la reserva {IdReserva} en la tarea {Tarea}.", id, nombre);
            }
        }

        if (actualizadas > 0)
            logger.LogInformation("{Tarea}: {Cantidad} reserva(s) actualizada(s).", nombre, actualizadas);
    }
}
