using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IBitacoraReservaDA;
using Abstracciones.Interfaces.DA.IReservaDA;
using Abstracciones.Interfaces.DA.IReservaSeguimientoDA;
using Abstracciones.Interfaces.DA.ITransaccionDA;
using Abstracciones.Modelos;
using Abstracciones.Opciones;
using Flujo.Implementaciones.TareaReservasFlujo;
using Flujo.Implementaciones.Validadores;
using Moq;
using SistemasReserva.Pruebas.Apoyo;

namespace SistemasReserva.Pruebas.Flujo;

/// <summary>Tarea automática: RN-05 (NoShow), RN-08 (expirar pendientes), idempotencia y concurrencia.</summary>
public class TareaReservasFlujoPruebas
{
    private const int IdReserva = 100;

    // "Ahora" es lunes 30/11/2026 a las 10:00 (la hora local del reloj de prueba es UTC).
    private static readonly DateTime Ahora = new(2026, 11, 30, 10, 0, 0);
    private static readonly byte[] Version = [9, 9, 9];

    private readonly Mock<IReservaSeguimientoDa> _seguimientoDa = new();
    private readonly Mock<IReservaDa> _reservaDa = new();
    private readonly Mock<IBitacoraReservaDa> _bitacoraDa = new();
    private readonly Mock<ITransaccionDa> _transaccion = new();
    private readonly List<BitacoraReserva> _bitacora = [];
    private readonly TareaReservasFlujo _flujo;

    public TareaReservasFlujoPruebas()
    {
        _transaccion.Setup(t => t.Ejecutar(It.IsAny<Func<Task<bool>>>()))
            .Returns((Func<Task<bool>> operacion) => operacion());

        _bitacoraDa.Setup(b => b.Registrar(It.IsAny<BitacoraReserva>()))
            .Callback<BitacoraReserva>(_bitacora.Add)
            .ReturnsAsync((BitacoraReserva b) => b);

        _flujo = new TareaReservasFlujo(
            _seguimientoDa.Object, _reservaDa.Object, _bitacoraDa.Object, _transaccion.Object,
            new ValidadorTransicionEstado(), new RecepcionOpciones { MinutosTolerancia = 15 },
            new RelojDePrueba(new DateTimeOffset(Ahora, TimeSpan.Zero)));
    }

    private static Reserva UnaReserva(EstadoReserva estado, DateTime inicio) => new()
    {
        IdReserva = IdReserva,
        IdRecurso = 1,
        IdUsuarioSolicita = 3,
        FechaInicio = inicio,
        FechaFin = inicio.AddHours(1),
        Asistentes = 4,
        Estado = estado,
        Version = Version
    };

    private void DadaUnaReserva(EstadoReserva estado, DateTime inicio)
    {
        var reserva = UnaReserva(estado, inicio);
        _reservaDa.Setup(d => d.ObtenerReserva(IdReserva)).ReturnsAsync(reserva);
        _reservaDa.Setup(d => d.ActualizarEstado(IdReserva, It.IsAny<EstadoReserva>(), It.IsAny<byte[]?>()))
            .ReturnsAsync(reserva);
    }

    private void VerificarQueNoSeCambioElEstado() =>
        _reservaDa.Verify(d => d.ActualizarEstado(It.IsAny<int>(), It.IsAny<EstadoReserva>(), It.IsAny<byte[]?>()), Times.Never);

    // ---------------- RN-05: NoShow ----------------

    [Fact]
    public async Task MarcarNoShow_AprobadaConPlazoVencido_PasaANoShowYSeAnotaComoSistema()
    {
        DadaUnaReserva(EstadoReserva.Aprobada, Ahora.AddMinutes(-16));

        var cambio = await _flujo.MarcarNoShow(IdReserva);

        Assert.True(cambio);
        _reservaDa.Verify(d => d.ActualizarEstado(IdReserva, EstadoReserva.NoShow, Version), Times.Once);

        var anotacion = Assert.Single(_bitacora);
        Assert.Null(anotacion.IdUsuario); // nulo = "Sistema"
        Assert.Equal(EstadoReserva.Aprobada, anotacion.EstadoAnterior);
        Assert.Equal(EstadoReserva.NoShow, anotacion.EstadoNuevo);
        Assert.Contains("15 minutos", anotacion.Comentario);
        Assert.Equal(Ahora, anotacion.Fecha);
    }

    [Fact]
    public async Task MarcarNoShow_JustoEnElLimiteDeLaTolerancia_NoCambiaNada()
    {
        // La entrega todavía se acepta hasta inicio + 15 minutos, así que ahí todavía no es NoShow.
        DadaUnaReserva(EstadoReserva.Aprobada, Ahora.AddMinutes(-15));

        var cambio = await _flujo.MarcarNoShow(IdReserva);

        Assert.False(cambio);
        VerificarQueNoSeCambioElEstado();
        Assert.Empty(_bitacora);
    }

    [Theory]
    [InlineData(EstadoReserva.Pendiente)]
    [InlineData(EstadoReserva.Rechazada)]
    [InlineData(EstadoReserva.Cancelada)]
    [InlineData(EstadoReserva.EnUso)]
    [InlineData(EstadoReserva.Completada)]
    [InlineData(EstadoReserva.NoShow)]
    public async Task MarcarNoShow_ReservaQueYaNoEstaAprobada_NoHaceNada(EstadoReserva estado)
    {
        DadaUnaReserva(estado, Ahora.AddHours(-2));

        var cambio = await _flujo.MarcarNoShow(IdReserva);

        Assert.False(cambio);
        VerificarQueNoSeCambioElEstado();
        Assert.Empty(_bitacora);
    }

    [Fact]
    public async Task MarcarNoShow_ReservaInexistente_DevuelveFalse()
    {
        _reservaDa.Setup(d => d.ObtenerReserva(IdReserva)).ReturnsAsync((Reserva?)null);

        Assert.False(await _flujo.MarcarNoShow(IdReserva));
        VerificarQueNoSeCambioElEstado();
    }

    [Fact]
    public async Task MarcarNoShow_SiLaTareaCorreDosVeces_NoDuplicaLaBitacora()
    {
        // La primera lectura la ve Aprobada; en la segunda corrida ya está NoShow.
        _reservaDa.SetupSequence(d => d.ObtenerReserva(IdReserva))
            .ReturnsAsync(UnaReserva(EstadoReserva.Aprobada, Ahora.AddMinutes(-30)))
            .ReturnsAsync(UnaReserva(EstadoReserva.NoShow, Ahora.AddMinutes(-30)));
        _reservaDa.Setup(d => d.ActualizarEstado(IdReserva, It.IsAny<EstadoReserva>(), It.IsAny<byte[]?>()))
            .ReturnsAsync(UnaReserva(EstadoReserva.NoShow, Ahora.AddMinutes(-30)));

        var primera = await _flujo.MarcarNoShow(IdReserva);
        var segunda = await _flujo.MarcarNoShow(IdReserva);

        Assert.True(primera);
        Assert.False(segunda);
        Assert.Single(_bitacora);
    }

    [Fact]
    public async Task MarcarNoShow_OtroProcesoCambioLaReservaPrimero_DevuelveFalseSinBitacoraNiError()
    {
        // Por ejemplo, Recepción registró la entrega justo después de que la tarea leyó la reserva.
        DadaUnaReserva(EstadoReserva.Aprobada, Ahora.AddMinutes(-30));
        _reservaDa.Setup(d => d.ActualizarEstado(IdReserva, EstadoReserva.NoShow, Version))
            .ThrowsAsync(new ConflictoException("La reserva fue modificada por otro usuario."));

        var cambio = await _flujo.MarcarNoShow(IdReserva);

        Assert.False(cambio);
        Assert.Empty(_bitacora);
    }

    [Fact]
    public async Task ObtenerReservasSinEntrega_ConsultaLasQueEmpezaronAntesDelLimiteDeTolerancia()
    {
        _seguimientoDa.Setup(d => d.ListarAprobadasConInicioAnteriorA(It.IsAny<DateTime>())).ReturnsAsync([IdReserva]);

        var ids = await _flujo.ObtenerReservasSinEntrega();

        Assert.Equal(new List<int> { IdReserva }, ids);
        // Ahora (10:00) menos 15 minutos de tolerancia.
        _seguimientoDa.Verify(d => d.ListarAprobadasConInicioAnteriorA(new DateTime(2026, 11, 30, 9, 45, 0)), Times.Once);
    }

    // ---------------- RN-08: expirar pendientes ----------------

    [Fact]
    public async Task ExpirarPendiente_InicioYaPaso_PasaACanceladaConElComentarioDeRN08()
    {
        DadaUnaReserva(EstadoReserva.Pendiente, Ahora.AddMinutes(-1));

        var cambio = await _flujo.ExpirarPendiente(IdReserva);

        Assert.True(cambio);
        _reservaDa.Verify(d => d.ActualizarEstado(IdReserva, EstadoReserva.Cancelada, Version), Times.Once);

        var anotacion = Assert.Single(_bitacora);
        Assert.Null(anotacion.IdUsuario);
        Assert.Equal(EstadoReserva.Pendiente, anotacion.EstadoAnterior);
        Assert.Equal(EstadoReserva.Cancelada, anotacion.EstadoNuevo);
        Assert.Equal("Expirada sin resolver", anotacion.Comentario);
    }

    [Fact]
    public async Task ExpirarPendiente_LlegaExactamenteLaHoraDeInicio_Expira()
    {
        DadaUnaReserva(EstadoReserva.Pendiente, Ahora);

        Assert.True(await _flujo.ExpirarPendiente(IdReserva));
    }

    [Fact]
    public async Task ExpirarPendiente_InicioFuturo_NoHaceNada()
    {
        DadaUnaReserva(EstadoReserva.Pendiente, Ahora.AddMinutes(1));

        var cambio = await _flujo.ExpirarPendiente(IdReserva);

        Assert.False(cambio);
        VerificarQueNoSeCambioElEstado();
        Assert.Empty(_bitacora);
    }

    [Theory]
    [InlineData(EstadoReserva.Aprobada)]
    [InlineData(EstadoReserva.Rechazada)]
    [InlineData(EstadoReserva.Cancelada)]
    [InlineData(EstadoReserva.EnUso)]
    [InlineData(EstadoReserva.Completada)]
    [InlineData(EstadoReserva.NoShow)]
    public async Task ExpirarPendiente_ReservaQueYaNoEstaPendiente_NoHaceNada(EstadoReserva estado)
    {
        // Un aprobador la resolvió justo antes de que corriera la tarea.
        DadaUnaReserva(estado, Ahora.AddHours(-1));

        var cambio = await _flujo.ExpirarPendiente(IdReserva);

        Assert.False(cambio);
        VerificarQueNoSeCambioElEstado();
        Assert.Empty(_bitacora);
    }

    [Fact]
    public async Task ExpirarPendiente_ElAprobadorGanoLaCarrera_DevuelveFalseSinBitacoraNiError()
    {
        DadaUnaReserva(EstadoReserva.Pendiente, Ahora.AddMinutes(-5));
        _reservaDa.Setup(d => d.ActualizarEstado(IdReserva, EstadoReserva.Cancelada, Version))
            .ThrowsAsync(new ConflictoException("La reserva fue modificada por otro usuario."));

        Assert.False(await _flujo.ExpirarPendiente(IdReserva));
        Assert.Empty(_bitacora);
    }

    [Fact]
    public async Task ObtenerPendientesVencidas_ConsultaLasQueEmpiezanHastaAhora()
    {
        _seguimientoDa.Setup(d => d.ListarPendientesConInicioHasta(It.IsAny<DateTime>())).ReturnsAsync([IdReserva, 101]);

        var ids = await _flujo.ObtenerPendientesVencidas();

        Assert.Equal(new List<int> { IdReserva, 101 }, ids);
        _seguimientoDa.Verify(d => d.ListarPendientesConInicioHasta(Ahora), Times.Once);
    }
}
