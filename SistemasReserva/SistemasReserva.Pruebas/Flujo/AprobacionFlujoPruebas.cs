using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IAprobacionDA;
using Abstracciones.Interfaces.DA.IBitacoraReservaDA;
using Abstracciones.Interfaces.DA.IReservaDA;
using Abstracciones.Interfaces.DA.ITransaccionDA;
using Abstracciones.Interfaces.Flujo.IValidadores;
using Abstracciones.Modelos;
using Flujo.Implementaciones.AprobacionFlujo;
using Flujo.Implementaciones.Validadores;
using Moq;

namespace SistemasReserva.Pruebas.Flujo;

/// <summary>Aprobar, rechazar y cancelar: RN-04, RN-09, RG-01, RG-05, la bitácora (RG-02) y el registro de decisiones.</summary>
public class AprobacionFlujoPruebas
{
    private const int IdRecurso = 1;
    private const int IdReserva = 100;
    private const int IdDuenio = 3;
    private const int IdAprobador = 2;

    // "Hoy" es martes 24/11/2026 a las 10:00; la reserva de las pruebas es el lunes 30/11/2026.
    private static readonly DateTime Lunes = new(2026, 11, 30);
    private static readonly byte[] Version = [1, 2, 3];

    private readonly Mock<IReservaDa> _reservaDa = new();
    private readonly Mock<IAprobacionDa> _aprobaciones = new();
    private readonly Mock<IBitacoraReservaDa> _bitacoraDa = new();
    private readonly Mock<ITransaccionDa> _transaccion = new();
    private readonly Mock<IValidadorAprobacion> _aprobacion = new();
    private readonly Mock<IValidadorDisponibilidadRecurso> _disponibilidad = new();
    private readonly Mock<IValidadorSolapamientoReserva> _solapamiento = new();
    private readonly AprobacionFlujo _flujo;

    public AprobacionFlujoPruebas()
    {
        // La transacción de prueba simplemente ejecuta la operación.
        _transaccion.Setup(t => t.Ejecutar(It.IsAny<Func<Task<bool>>>()))
            .Returns((Func<Task<bool>> operacion) => operacion());

        _aprobacion.Setup(a => a.PuedeAprobar(IdAprobador, IdRecurso)).ReturnsAsync(true);

        _flujo = new AprobacionFlujo(
            _reservaDa.Object, _bitacoraDa.Object, _aprobaciones.Object, _transaccion.Object,
            new ValidadorTransicionEstado(), _aprobacion.Object,
            _disponibilidad.Object, _solapamiento.Object,
            new RelojFijo(new DateTimeOffset(2026, 11, 24, 10, 0, 0, TimeSpan.Zero)));
    }

    private void DadaUnaReserva(EstadoReserva estado, int idDuenio = IdDuenio, DateTime? inicio = null)
    {
        var reserva = new Reserva
        {
            IdReserva = IdReserva,
            IdRecurso = IdRecurso,
            IdUsuarioSolicita = idDuenio,
            FechaInicio = inicio ?? Lunes.AddHours(9),
            FechaFin = (inicio ?? Lunes.AddHours(9)).AddHours(1),
            Asistentes = 4,
            Estado = estado,
            Version = Version
        };

        _reservaDa.Setup(d => d.ObtenerReserva(IdReserva)).ReturnsAsync(reserva);
        _reservaDa.Setup(d => d.ActualizarEstado(IdReserva, It.IsAny<EstadoReserva>(), It.IsAny<byte[]?>()))
            .ReturnsAsync(reserva);
    }

    private void VerificarQueNoSeCambioElEstado() =>
        _reservaDa.Verify(d => d.ActualizarEstado(It.IsAny<int>(), It.IsAny<EstadoReserva>(), It.IsAny<byte[]?>()),
            Times.Never);

    // ---------------- Aprobar ----------------

    [Fact]
    public async Task Aprobar_ReservaPendiente_CambiaEstadoYRegistraEnBitacora()
    {
        DadaUnaReserva(EstadoReserva.Pendiente);

        await _flujo.Aprobar(IdAprobador, IdReserva, "Todo en orden");

        // Se pasa la versión leída: así se detecta si alguien más la cambió (409).
        _reservaDa.Verify(d => d.ActualizarEstado(IdReserva, EstadoReserva.Aprobada,
            It.Is<byte[]?>(v => v != null && v.SequenceEqual(Version))), Times.Once);

        // RG-02
        _bitacoraDa.Verify(d => d.Registrar(It.Is<BitacoraReserva>(b =>
            b.IdReserva == IdReserva &&
            b.IdUsuario == IdAprobador &&
            b.EstadoAnterior == EstadoReserva.Pendiente &&
            b.EstadoNuevo == EstadoReserva.Aprobada &&
            b.Comentario == "Todo en orden")), Times.Once);
    }

    [Fact]
    public async Task Aprobar_GuardaLaDecisionDelAprobador()
    {
        DadaUnaReserva(EstadoReserva.Pendiente);

        await _flujo.Aprobar(IdAprobador, IdReserva, "Todo en orden");

        _aprobaciones.Verify(d => d.Registrar(It.Is<Aprobacion>(a =>
            a.IdReserva == IdReserva &&
            a.IdAprobador == IdAprobador &&
            a.Aprobada &&
            a.Comentario == "Todo en orden")), Times.Once);
    }

    [Fact]
    public async Task Aprobar_ReservaPendiente_RevalidaHorarioYSolapamiento_RG05()
    {
        DadaUnaReserva(EstadoReserva.Pendiente);

        await _flujo.Aprobar(IdAprobador, IdReserva, null);

        _disponibilidad.Verify(v => v.Validar(IdRecurso, Lunes.AddHours(9), Lunes.AddHours(10), 4), Times.Once);
        _solapamiento.Verify(v => v.Validar(IdRecurso, Lunes.AddHours(9), Lunes.AddHours(10), IdReserva), Times.Once);
    }

    [Fact]
    public async Task Aprobar_SiAlRevalidarYaHayUnaReservaSolapada_PropagaElConflictoYNoCambiaElEstado()
    {
        DadaUnaReserva(EstadoReserva.Pendiente);
        _solapamiento.Setup(v => v.Validar(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int?>()))
            .ThrowsAsync(new ConflictoException("El horario ya está ocupado."));

        await Assert.ThrowsAsync<ConflictoException>(() => _flujo.Aprobar(IdAprobador, IdReserva, null));

        VerificarQueNoSeCambioElEstado();
        _aprobaciones.Verify(d => d.Registrar(It.IsAny<Aprobacion>()), Times.Never);
    }

    [Fact]
    public async Task Aprobar_SuPropiaReserva_LanzaAccesoDenegado_RN04()
    {
        DadaUnaReserva(EstadoReserva.Pendiente, idDuenio: IdAprobador);

        await Assert.ThrowsAsync<AccesoDenegadoException>(() => _flujo.Aprobar(IdAprobador, IdReserva, null));

        VerificarQueNoSeCambioElEstado();
    }

    [Fact]
    public async Task Aprobar_AprobadorQueNoEsResponsableDelRecurso_LanzaAccesoDenegado_RN09()
    {
        DadaUnaReserva(EstadoReserva.Pendiente);
        _aprobacion.Setup(a => a.PuedeAprobar(IdAprobador, IdRecurso)).ReturnsAsync(false);

        await Assert.ThrowsAsync<AccesoDenegadoException>(() => _flujo.Aprobar(IdAprobador, IdReserva, null));

        VerificarQueNoSeCambioElEstado();
    }

    [Fact]
    public async Task Aprobar_ReservaQueNoEstaPendiente_LanzaReglaNegocio()
    {
        DadaUnaReserva(EstadoReserva.Aprobada);

        var ex = await Assert.ThrowsAsync<ReglaNegocioException>(() => _flujo.Aprobar(IdAprobador, IdReserva, null));

        Assert.Equal("HU-10", ex.CodigoRegla);
        VerificarQueNoSeCambioElEstado();
    }

    [Fact]
    public async Task Aprobar_ReservaQueYaEmpezo_LanzaReglaNegocio()
    {
        DadaUnaReserva(EstadoReserva.Pendiente, inicio: new DateTime(2026, 11, 24, 9, 0, 0));

        var ex = await Assert.ThrowsAsync<ReglaNegocioException>(() => _flujo.Aprobar(IdAprobador, IdReserva, null));

        Assert.Equal("HU-10", ex.CodigoRegla);
        VerificarQueNoSeCambioElEstado();
    }

    [Fact]
    public async Task Aprobar_ReservaInexistente_LanzaNoEncontrado()
    {
        _reservaDa.Setup(d => d.ObtenerReserva(IdReserva)).ReturnsAsync((Reserva?)null);

        await Assert.ThrowsAsync<NoEncontradoException>(() => _flujo.Aprobar(IdAprobador, IdReserva, null));
    }

    // ---------------- Rechazar ----------------

    [Fact]
    public async Task Rechazar_ConComentario_CambiaAEstadoRechazadaYRegistraEnBitacora()
    {
        DadaUnaReserva(EstadoReserva.Pendiente);

        await _flujo.Rechazar(IdAprobador, IdReserva, "  Sala en uso por la facultad  ");

        _reservaDa.Verify(d => d.ActualizarEstado(IdReserva, EstadoReserva.Rechazada, It.IsAny<byte[]?>()), Times.Once);
        _bitacoraDa.Verify(d => d.Registrar(It.Is<BitacoraReserva>(b =>
            b.EstadoAnterior == EstadoReserva.Pendiente &&
            b.EstadoNuevo == EstadoReserva.Rechazada &&
            b.Comentario == "Sala en uso por la facultad")), Times.Once);
    }

    [Fact]
    public async Task Rechazar_GuardaLaDecisionDelAprobadorComoNoAprobada()
    {
        DadaUnaReserva(EstadoReserva.Pendiente);

        await _flujo.Rechazar(IdAprobador, IdReserva, "Sala en uso");

        _aprobaciones.Verify(d => d.Registrar(It.Is<Aprobacion>(a =>
            a.IdReserva == IdReserva &&
            a.IdAprobador == IdAprobador &&
            !a.Aprobada &&
            a.Comentario == "Sala en uso")), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Rechazar_SinComentario_LanzaReglaNegocio(string? comentario)
    {
        DadaUnaReserva(EstadoReserva.Pendiente);

        var ex = await Assert.ThrowsAsync<ReglaNegocioException>(() => _flujo.Rechazar(IdAprobador, IdReserva, comentario));

        Assert.Equal("HU-10", ex.CodigoRegla);
        VerificarQueNoSeCambioElEstado();
    }

    [Fact]
    public async Task Rechazar_SuPropiaReserva_LanzaAccesoDenegado_RN04()
    {
        DadaUnaReserva(EstadoReserva.Pendiente, idDuenio: IdAprobador);

        await Assert.ThrowsAsync<AccesoDenegadoException>(() => _flujo.Rechazar(IdAprobador, IdReserva, "No"));

        VerificarQueNoSeCambioElEstado();
    }

    // ---------------- Cancelar ----------------

    [Theory]
    [InlineData(EstadoReserva.Pendiente)]
    [InlineData(EstadoReserva.Aprobada)]
    public async Task Cancelar_ReservaPropiaPendienteOAprobada_CambiaACanceladaYRegistraEnBitacora(EstadoReserva estado)
    {
        DadaUnaReserva(estado);

        await _flujo.Cancelar(IdDuenio, IdReserva);

        _reservaDa.Verify(d => d.ActualizarEstado(IdReserva, EstadoReserva.Cancelada, It.IsAny<byte[]?>()), Times.Once);
        _bitacoraDa.Verify(d => d.Registrar(It.Is<BitacoraReserva>(b =>
            b.IdUsuario == IdDuenio &&
            b.EstadoAnterior == estado &&
            b.EstadoNuevo == EstadoReserva.Cancelada)), Times.Once);
    }

    [Fact]
    public async Task Cancelar_ReservaDeOtroUsuario_LanzaAccesoDenegado()
    {
        DadaUnaReserva(EstadoReserva.Aprobada);

        await Assert.ThrowsAsync<AccesoDenegadoException>(() => _flujo.Cancelar(99, IdReserva));

        VerificarQueNoSeCambioElEstado();
    }

    [Theory]
    [InlineData(EstadoReserva.EnUso)]
    [InlineData(EstadoReserva.Completada)]
    [InlineData(EstadoReserva.Rechazada)]
    [InlineData(EstadoReserva.Cancelada)]
    [InlineData(EstadoReserva.NoShow)]
    public async Task Cancelar_ReservaEnEstadoQueNoPermiteCancelar_LanzaRG01(EstadoReserva estado)
    {
        DadaUnaReserva(estado);

        var ex = await Assert.ThrowsAsync<ReglaNegocioException>(() => _flujo.Cancelar(IdDuenio, IdReserva));

        Assert.Equal("RG-01", ex.CodigoRegla);
        VerificarQueNoSeCambioElEstado();
    }

    [Fact]
    public async Task Cancelar_ReservaQueYaEmpezo_LanzaReglaNegocio()
    {
        DadaUnaReserva(EstadoReserva.Aprobada, inicio: new DateTime(2026, 11, 24, 9, 0, 0));

        var ex = await Assert.ThrowsAsync<ReglaNegocioException>(() => _flujo.Cancelar(IdDuenio, IdReserva));

        Assert.Equal("HU-08", ex.CodigoRegla);
        VerificarQueNoSeCambioElEstado();
    }

    private sealed class RelojFijo(DateTimeOffset ahora) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => ahora;

        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }
}