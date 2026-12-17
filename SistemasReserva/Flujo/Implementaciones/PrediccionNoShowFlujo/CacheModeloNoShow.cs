using System.Collections.Concurrent;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace Flujo.Implementaciones.PrediccionNoShowFlujo;

/// <summary>
/// Caché en memoria del modelo entrenado de ML.NET (Singleton) para evitar re-entrenar SdcaLogisticRegression
/// en cada petición. Protege el entrenamiento concurrente con un semáforo y reutiliza motores por hilo con un pool.
/// </summary>
public sealed class CacheModeloNoShow(TimeProvider reloj, TimeSpan vigencia)
{
    public static readonly TimeSpan VigenciaPorDefecto = TimeSpan.FromMinutes(10);

    private readonly SemaphoreSlim _cerrojo = new(1, 1);
    private volatile EntradaCache? _actual;

    public CacheModeloNoShow(TimeProvider reloj) : this(reloj, VigenciaPorDefecto)
    {
    }

    internal async Task<ModeloNoShowEntrenado?> ObtenerOEntrenarAsync(Func<Task<ModeloNoShowEntrenado?>> entrenar)
    {
        if (ObtenerVigente() is { } vigente)
            return vigente.Modelo;

        await _cerrojo.WaitAsync();
        try
        {
            if (ObtenerVigente() is { } yaEntrenado)
                return yaEntrenado.Modelo;

            var modelo = await entrenar();
            if (modelo is null)
                return null;

            _actual = new EntradaCache(modelo, reloj.GetUtcNow().Add(vigencia));
            return modelo;
        }
        finally
        {
            _cerrojo.Release();
        }
    }

    public void Invalidar() => _actual = null;

    private EntradaCache? ObtenerVigente()
    {
        var entrada = _actual;
        return entrada is not null && reloj.GetUtcNow() < entrada.ExpiraEn ? entrada : null;
    }

    private sealed record EntradaCache(ModeloNoShowEntrenado Modelo, DateTimeOffset ExpiraEn);
}

internal sealed class ModeloNoShowEntrenado(
    MLContext ml,
    ITransformer modelo,
    IReadOnlyDictionary<int, (int Total, int NoShows)> conteosPorUsuario)
{
    // PredictionEngine no es thread-safe; se presta uno por predicción y se devuelve al pool al terminar.
    private readonly ConcurrentBag<PredictionEngine<EntradaNoShow, SalidaNoShow>> _motores = [];

    public IReadOnlyDictionary<int, (int Total, int NoShows)> ConteosPorUsuario => conteosPorUsuario;

    public SalidaNoShow Predecir(EntradaNoShow entrada)
    {
        if (!_motores.TryTake(out var motor))
            motor = ml.Model.CreatePredictionEngine<EntradaNoShow, SalidaNoShow>(modelo);

        try
        {
            return motor.Predict(entrada);
        }
        finally
        {
            _motores.Add(motor);
        }
    }
}

internal sealed class EntradaNoShow
{
    public float TasaNoShowUsuario { get; set; }
    public float HorasAnticipacion { get; set; }
    public float TipoRecurso { get; set; }
    public bool EsNoShow { get; set; }
}

internal sealed class SalidaNoShow
{
    [ColumnName("PredictedLabel")]
    public bool PredictedLabel { get; set; }
    public float Probability { get; set; }
    public float Score { get; set; }
}
