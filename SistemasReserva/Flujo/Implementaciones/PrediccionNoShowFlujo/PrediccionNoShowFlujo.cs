using Abstracciones.DTOs.Reserva;
using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IReservaConsultaDA;
using Abstracciones.Interfaces.DA.IReservaDA;
using Abstracciones.Interfaces.Flujo.IPrediccionNoShowFlujo;
using Abstracciones.Modelos;
using Microsoft.ML;

namespace Flujo.Implementaciones.PrediccionNoShowFlujo;

/// <summary>
/// HU-18: predice con ML.NET (clasificación binaria SdcaLogisticRegression) la probabilidad de que una reserva
/// termine en NoShow según el historial del usuario, la anticipación y el tipo de recurso. Es solo informativa.
/// </summary>
public class PrediccionNoShowFlujo(
    IReservaDa reservaDa,
    IReservaConsultaDa consultaDa,
    CacheModeloNoShow cache) : IPrediccionNoShowFlujo
{
    public const int MinimoMuestras = 10;

    public PrediccionNoShowFlujo(IReservaDa reservaDa, IReservaConsultaDa consultaDa)
        : this(reservaDa, consultaDa, new CacheModeloNoShow(TimeProvider.System))
    {
    }

    public async Task<RiesgoNoShowDto> PredecirRiesgo(int idReserva)
    {
        var reserva = await reservaDa.ObtenerReserva(idReserva)
                      ?? throw new NoEncontradoException($"No existe la reserva {idReserva}.");

        var modeloCache = await cache.ObtenerOEntrenarAsync(EntrenarAsync);
        if (modeloCache is null)
            return new RiesgoNoShowDto(idReserva, null, "Sin datos suficientes", false);

        var (totalUsuario, noShowUsuario) = modeloCache.ConteosPorUsuario.GetValueOrDefault(reserva.IdUsuarioSolicita);
        var tasaUsuario = totalUsuario == 0 ? 0.25f : (float)noShowUsuario / totalUsuario;

        var prediccion = modeloCache.Predecir(new EntradaNoShow
        {
            TasaNoShowUsuario = tasaUsuario,
            HorasAnticipacion = CalcularHorasAnticipacion(reserva),
            TipoRecurso = (float)(reserva.Recurso?.Tipo ?? TipoRecurso.Sala)
        });

        var porcentaje = Math.Clamp((int)Math.Round(prediccion.Probability * 100), 0, 100);
        return new RiesgoNoShowDto(idReserva, porcentaje, $"{porcentaje}%", true);
    }

    private async Task<ModeloNoShowEntrenado?> EntrenarAsync()
    {
        var historial = await consultaDa.ListarHistorialParaMl();
        if (historial.Count < MinimoMuestras
            || !historial.Any(r => r.Estado == EstadoReserva.NoShow)
            || !historial.Any(r => r.Estado == EstadoReserva.Completada))
        {
            return null;
        }

        // Para cada registro del historial calculamos la tasa de NoShow previa del usuario para no filtrar futuro.
        var conteosPorUsuario = new Dictionary<int, (int Total, int NoShows)>();
        var ejemplos = new List<EntradaNoShow>(historial.Count);

        foreach (var item in historial)
        {
            var (totalPrevio, noShowPrevio) = conteosPorUsuario.GetValueOrDefault(item.IdUsuarioSolicita);
            var tasaPrevia = totalPrevio == 0 ? 0.25f : (float)noShowPrevio / totalPrevio;
            var esNoShow = item.Estado == EstadoReserva.NoShow;

            ejemplos.Add(new EntradaNoShow
            {
                TasaNoShowUsuario = tasaPrevia,
                HorasAnticipacion = CalcularHorasAnticipacion(item),
                TipoRecurso = (float)(item.Recurso?.Tipo ?? TipoRecurso.Sala),
                EsNoShow = esNoShow
            });

            conteosPorUsuario[item.IdUsuarioSolicita] = (totalPrevio + 1, noShowPrevio + (esNoShow ? 1 : 0));
        }

        var ml = new MLContext(seed: 42);
        var datos = ml.Data.LoadFromEnumerable(ejemplos);
        var pipeline = ml.Transforms
            .Concatenate("Features", nameof(EntradaNoShow.TasaNoShowUsuario), nameof(EntradaNoShow.HorasAnticipacion), nameof(EntradaNoShow.TipoRecurso))
            .Append(ml.BinaryClassification.Trainers.SdcaLogisticRegression(labelColumnName: nameof(EntradaNoShow.EsNoShow), featureColumnName: "Features"));

        var modelo = pipeline.Fit(datos);
        return new ModeloNoShowEntrenado(ml, modelo, conteosPorUsuario);
    }

    private static float CalcularHorasAnticipacion(Reserva r) =>
        (float)Math.Max(0, (r.FechaInicio - r.FechaCreacion).TotalHours);
}
