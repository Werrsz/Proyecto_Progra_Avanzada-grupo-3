using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IReservaConsultaDA;
using Abstracciones.Interfaces.DA.IReservaDA;
using Abstracciones.Modelos;
using Flujo.Implementaciones.PrediccionNoShowFlujo;
using Moq;

namespace SistemasReserva.Pruebas.Flujo;

/// <summary>HU-18: predicción de riesgo de NoShow con ML.NET (datos insuficientes, predicción 0-100% y 404).</summary>
public class PrediccionNoShowFlujoPruebas
{
    private readonly Mock<IReservaDa> _reservaDa = new();
    private readonly Mock<IReservaConsultaDa> _consultaDa = new();
    private readonly PrediccionNoShowFlujo _flujo;

    public PrediccionNoShowFlujoPruebas()
    {
        _flujo = new PrediccionNoShowFlujo(_reservaDa.Object, _consultaDa.Object);
    }

    [Fact]
    public async Task PredecirRiesgo_ReservaInexistente_LanzaNoEncontrado()
    {
        _reservaDa.Setup(d => d.ObtenerReserva(99)).ReturnsAsync((Reserva?)null);

        await Assert.ThrowsAsync<NoEncontradoException>(() => _flujo.PredecirRiesgo(99));
    }

    [Fact]
    public async Task PredecirRiesgo_HistorialInsuficiente_DevuelveSinDatosSuficientes()
    {
        _reservaDa.Setup(d => d.ObtenerReserva(1)).ReturnsAsync(CrearReserva(1, 3, EstadoReserva.Pendiente, 24));
        _consultaDa.Setup(d => d.ListarHistorialParaMl()).ReturnsAsync([
            CrearReserva(2, 3, EstadoReserva.Completada, 48),
            CrearReserva(3, 3, EstadoReserva.NoShow, 2)
        ]);

        var resultado = await _flujo.PredecirRiesgo(1);

        Assert.False(resultado.TieneDatosSuficientes);
        Assert.Null(resultado.Porcentaje);
        Assert.Equal("Sin datos suficientes", resultado.Etiqueta);
    }

    [Fact]
    public async Task PredecirRiesgo_HistorialSuficiente_DevuelvePorcentajeValido()
    {
        _reservaDa.Setup(d => d.ObtenerReserva(100)).ReturnsAsync(CrearReserva(100, 3, EstadoReserva.Pendiente, 2));
        _consultaDa.Setup(d => d.ListarHistorialParaMl()).ReturnsAsync(CrearHistorialSuficiente());

        var resultado = await _flujo.PredecirRiesgo(100);

        Assert.True(resultado.TieneDatosSuficientes);
        Assert.NotNull(resultado.Porcentaje);
        Assert.InRange(resultado.Porcentaje!.Value, 0, 100);
        Assert.EndsWith("%", resultado.Etiqueta);
    }

    [Fact]
    public async Task PredecirRiesgo_MultiplesLlamadasConcurrentes_EntrenaUnaSolaVez()
    {
        _reservaDa.Setup(d => d.ObtenerReserva(100)).ReturnsAsync(CrearReserva(100, 3, EstadoReserva.Pendiente, 2));
        _reservaDa.Setup(d => d.ObtenerReserva(101)).ReturnsAsync(CrearReserva(101, 3, EstadoReserva.Pendiente, 48));
        _consultaDa.Setup(d => d.ListarHistorialParaMl()).ReturnsAsync(CrearHistorialSuficiente());

        var reloj = new RelojMutable(new DateTimeOffset(2026, 12, 16, 12, 0, 0, TimeSpan.Zero));
        var cache = new CacheModeloNoShow(reloj, TimeSpan.FromMinutes(10));
        var flujo = new PrediccionNoShowFlujo(_reservaDa.Object, _consultaDa.Object, cache);

        var resultados = await Task.WhenAll(
            flujo.PredecirRiesgo(100),
            flujo.PredecirRiesgo(101),
            flujo.PredecirRiesgo(100));

        Assert.All(resultados, r => Assert.True(r.TieneDatosSuficientes));
        _consultaDa.Verify(d => d.ListarHistorialParaMl(), Times.Once);
    }

    [Fact]
    public async Task PredecirRiesgo_CacheExpirada_ReentrenaModelo()
    {
        _reservaDa.Setup(d => d.ObtenerReserva(100)).ReturnsAsync(CrearReserva(100, 3, EstadoReserva.Pendiente, 2));
        _consultaDa.Setup(d => d.ListarHistorialParaMl()).ReturnsAsync(CrearHistorialSuficiente());

        var reloj = new RelojMutable(new DateTimeOffset(2026, 12, 16, 12, 0, 0, TimeSpan.Zero));
        var cache = new CacheModeloNoShow(reloj, TimeSpan.FromMinutes(10));
        var flujo = new PrediccionNoShowFlujo(_reservaDa.Object, _consultaDa.Object, cache);

        await flujo.PredecirRiesgo(100);
        reloj.Avanzar(TimeSpan.FromMinutes(11));
        await flujo.PredecirRiesgo(100);

        _consultaDa.Verify(d => d.ListarHistorialParaMl(), Times.Exactly(2));
    }

    private static List<Reserva> CrearHistorialSuficiente()
    {
        var historial = new List<Reserva>();
        for (var i = 1; i <= 8; i++)
            historial.Add(CrearReserva(i, 3, EstadoReserva.Completada, 72));
        for (var i = 9; i <= 14; i++)
            historial.Add(CrearReserva(i, 3, EstadoReserva.NoShow, 2));
        return historial;
    }

    private sealed class RelojMutable(DateTimeOffset ahora) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => ahora;
        public void Avanzar(TimeSpan delta) => ahora = ahora.Add(delta);
    }

    private static Reserva CrearReserva(int id, int idUsuario, EstadoReserva estado, int horasAnticipacion)
    {
        var inicio = new DateTime(2026, 12, 10, 10, 0, 0).AddDays(id);
        return new Reserva
        {
            IdReserva = id,
            IdRecurso = 1,
            IdUsuarioSolicita = idUsuario,
            FechaInicio = inicio,
            FechaFin = inicio.AddHours(2),
            FechaCreacion = inicio.AddHours(-horasAnticipacion),
            Estado = estado,
            Recurso = new Recurso { IdRecurso = 1, Tipo = TipoRecurso.Sala }
        };
    }
}
