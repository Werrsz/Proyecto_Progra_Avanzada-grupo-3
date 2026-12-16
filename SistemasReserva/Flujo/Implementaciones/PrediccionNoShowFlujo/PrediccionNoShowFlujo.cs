using Abstracciones.DTOs.Reserva;
using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IReservaConsultaDA;
using Abstracciones.Interfaces.DA.IReservaDA;
using Abstracciones.Interfaces.Flujo.IPrediccionNoShowFlujo;
using Abstracciones.Modelos;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace Flujo.Implementaciones.PrediccionNoShowFlujo;

/// <summary>
/// HU-18: predice con ML.NET (clasificación binaria SdcaLogisticRegression) la probabilidad de que una reserva
/// termine en NoShow según el historial del usuario, la anticipación y el tipo de recurso. Es solo informativa.
/// </summary>
public class PrediccionNoShowFlujo(IReservaDa reservaDa, IReservaConsultaDa consultaDa) : IPrediccionNoShowFlujo
{
    public const int MinimoMuestras = 10;

    public async Task<RiesgoNoShowDto> PredecirRiesgo(int idReserva)
    {
        var reserva = await reservaDa.ObtenerReserva(idReserva)
                      ?? throw new NoEncontradoException($"No existe la reserva {idReserva}.");

        var historial = await consultaDa.ListarHistorialParaMl();
        if (historial.Count < MinimoMuestras
            || !historial.Any(r => r.Estado == EstadoReserva.NoShow)
            || !historial.Any(r => r.Estado == EstadoReserva.Completada))
        {
            return new RiesgoNoShowDto(idReserva, null, "Sin datos suficientes", false);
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
        var motor = ml.Model.CreatePredictionEngine<EntradaNoShow, SalidaNoShow>(modelo);

        var (totalUsuario, noShowUsuario) = conteosPorUsuario.GetValueOrDefault(reserva.IdUsuarioSolicita);
        var tasaUsuario = totalUsuario == 0 ? 0.25f : (float)noShowUsuario / totalUsuario;

        var prediccion = motor.Predict(new EntradaNoShow
        {
            TasaNoShowUsuario = tasaUsuario,
            HorasAnticipacion = CalcularHorasAnticipacion(reserva),
            TipoRecurso = (float)(reserva.Recurso?.Tipo ?? TipoRecurso.Sala)
        });

        var porcentaje = Math.Clamp((int)Math.Round(prediccion.Probability * 100), 0, 100);
        return new RiesgoNoShowDto(idReserva, porcentaje, $"{porcentaje}%", true);
    }

    private static float CalcularHorasAnticipacion(Reserva r) =>
        (float)Math.Max(0, (r.FechaInicio - r.FechaCreacion).TotalHours);

    private sealed class EntradaNoShow
    {
        public float TasaNoShowUsuario { get; set; }
        public float HorasAnticipacion { get; set; }
        public float TipoRecurso { get; set; }
        public bool EsNoShow { get; set; }
    }

    private sealed class SalidaNoShow
    {
        [ColumnName("PredictedLabel")]
        public bool PredictedLabel { get; set; }
        public float Probability { get; set; }
        public float Score { get; set; }
    }
}
