using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IAprobacionDA;
using Abstracciones.Interfaces.DA.IBitacoraReservaDA;
using Abstracciones.Interfaces.DA.IReservaDA;
using Abstracciones.Modelos;
using Flujo.Implementaciones.HistorialReservaFlujo;
using Moq;

namespace SistemasReserva.Pruebas.Flujo;

/// <summary>HU-16 y sección 6.2: historial completo de una reserva.</summary>
public class HistorialReservaFlujoPruebas
{
    private const int IdReserva = 100;

    private readonly Mock<IReservaDa> _reservaDa = new();
    private readonly Mock<IBitacoraReservaDa> _bitacoraDa = new();
    private readonly Mock<IAprobacionDa> _aprobacionDa = new();
    private readonly HistorialReservaFlujo _flujo;

    public HistorialReservaFlujoPruebas()
    {
        _flujo = new HistorialReservaFlujo(_reservaDa.Object, _bitacoraDa.Object, _aprobacionDa.Object);
    }

    private void DadaUnaReservaExistente() =>
        _reservaDa.Setup(d => d.ObtenerReserva(IdReserva)).ReturnsAsync(new Reserva { IdReserva = IdReserva });

    [Fact]
    public async Task ObtenerHistorial_DevuelveBitacoraYAprobacionesEnElOrdenDeLaConsulta()
    {
        DadaUnaReservaExistente();
        _bitacoraDa.Setup(d => d.ListarPorReserva(IdReserva)).ReturnsAsync(
        [
            new BitacoraReserva { IdBitacora = 1, IdReserva = IdReserva, IdUsuario = 3, Usuario = new Usuario { Nombre = "Ana" },
                EstadoAnterior = null, EstadoNuevo = EstadoReserva.Pendiente, Comentario = "Reserva creada", Fecha = new DateTime(2026, 11, 20, 9, 0, 0) },
            new BitacoraReserva { IdBitacora = 2, IdReserva = IdReserva, IdUsuario = 2, Usuario = new Usuario { Nombre = "Beto" },
                EstadoAnterior = EstadoReserva.Pendiente, EstadoNuevo = EstadoReserva.Aprobada, Comentario = "Aprobada", Fecha = new DateTime(2026, 11, 21, 9, 0, 0) }
        ]);
        _aprobacionDa.Setup(d => d.ListarPorReserva(IdReserva)).ReturnsAsync(
        [
            new Aprobacion { IdAprobacion = 5, IdReserva = IdReserva, IdAprobador = 2, Aprobador = new Usuario { Nombre = "Beto" },
                Aprobada = true, Comentario = "Todo bien", Fecha = new DateTime(2026, 11, 21, 9, 0, 0) }
        ]);

        var historial = await _flujo.ObtenerHistorial(IdReserva);

        Assert.Equal(IdReserva, historial.IdReserva);
        Assert.Equal(new[] { 1, 2 }, historial.Bitacora.Select(b => b.IdBitacora));
        Assert.Equal("Ana", historial.Bitacora[0].Usuario);
        Assert.Null(historial.Bitacora[0].EstadoAnterior);

        var decision = Assert.Single(historial.Aprobaciones);
        Assert.True(decision.Aprobada);
        Assert.Equal("Beto", decision.Aprobador);
        Assert.Equal("Todo bien", decision.Comentario);
    }

    [Fact]
    public async Task ObtenerHistorial_CambioHechoPorLaTareaAutomatica_SeMuestraComoSistema()
    {
        DadaUnaReservaExistente();
        _bitacoraDa.Setup(d => d.ListarPorReserva(IdReserva)).ReturnsAsync(
        [
            new BitacoraReserva { IdBitacora = 3, IdReserva = IdReserva, IdUsuario = null, Usuario = null,
                EstadoAnterior = EstadoReserva.Aprobada, EstadoNuevo = EstadoReserva.NoShow, Comentario = "Sin entrega", Fecha = DateTime.UtcNow }
        ]);
        _aprobacionDa.Setup(d => d.ListarPorReserva(IdReserva)).ReturnsAsync([]);

        var historial = await _flujo.ObtenerHistorial(IdReserva);

        Assert.Equal("Sistema", Assert.Single(historial.Bitacora).Usuario);
        Assert.Null(historial.Bitacora[0].IdUsuario);
    }

    [Fact]
    public async Task ObtenerHistorial_SinRegistros_DevuelveListasVacias()
    {
        DadaUnaReservaExistente();
        _bitacoraDa.Setup(d => d.ListarPorReserva(IdReserva)).ReturnsAsync([]);
        _aprobacionDa.Setup(d => d.ListarPorReserva(IdReserva)).ReturnsAsync([]);

        var historial = await _flujo.ObtenerHistorial(IdReserva);

        Assert.Empty(historial.Bitacora);
        Assert.Empty(historial.Aprobaciones);
    }

    [Fact]
    public async Task ObtenerHistorial_ReservaInexistente_LanzaNoEncontradoSinConsultarLaBitacora()
    {
        _reservaDa.Setup(d => d.ObtenerReserva(IdReserva)).ReturnsAsync((Reserva?)null);

        await Assert.ThrowsAsync<NoEncontradoException>(() => _flujo.ObtenerHistorial(IdReserva));

        _bitacoraDa.Verify(d => d.ListarPorReserva(It.IsAny<int>()), Times.Never);
        _aprobacionDa.Verify(d => d.ListarPorReserva(It.IsAny<int>()), Times.Never);
    }
}
