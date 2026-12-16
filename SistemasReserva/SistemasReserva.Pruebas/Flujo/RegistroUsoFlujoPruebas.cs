using Abstracciones.DTOs.RegistroUso;
using Abstracciones.DTOs.Reserva;
using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IBitacoraReservaDA;
using Abstracciones.Interfaces.DA.IRegistroUsoDA;
using Abstracciones.Interfaces.DA.IReservaConsultaDA;
using Abstracciones.Interfaces.DA.IReservaDA;
using Abstracciones.Interfaces.DA.ITransaccionDA;
using Abstracciones.Modelos;
using Abstracciones.Opciones;
using Flujo.Implementaciones.RegistroUsoFlujo;
using Flujo.Implementaciones.Validadores;
using Moq;
using SistemasReserva.Pruebas.Apoyo;

namespace SistemasReserva.Pruebas.Flujo;

/// <summary>Entrega y devolución en Recepción: HU-11, HU-12, RN-07, RG-01 y la bitácora (RG-02).</summary>
public class RegistroUsoFlujoPruebas
{
    private const int IdReserva = 100;
    private const int IdRecurso = 1;
    private const int IdDuenio = 3;
    private const int IdRecepcion = 4;
    private const int IdRegistro = 7;

    // "Ahora" es lunes 30/11/2026 a las 10:00 (la hora local del reloj de prueba es UTC).
    private static readonly DateTime Ahora = new(2026, 11, 30, 10, 0, 0);
    private static readonly byte[] Version = [1, 2, 3];

    private readonly Mock<IReservaDa> _reservaDa = new();
    private readonly Mock<IBitacoraReservaDa> _bitacoraDa = new();
    private readonly Mock<IRegistroUsoDa> _registroDa = new();
    private readonly Mock<IReservaConsultaDa> _consultaDa = new();
    private readonly Mock<ITransaccionDa> _transaccion = new();
    private readonly RecepcionOpciones _opciones = new() { MinutosTolerancia = 15 };
    private readonly List<BitacoraReserva> _bitacora = [];
    private readonly RegistroUsoFlujo _flujo;

    public RegistroUsoFlujoPruebas()
    {
        // La transacción de prueba simplemente ejecuta la operación.
        _transaccion.Setup(t => t.Ejecutar(It.IsAny<Func<Task<bool>>>()))
            .Returns((Func<Task<bool>> operacion) => operacion());

        _bitacoraDa.Setup(b => b.Registrar(It.IsAny<BitacoraReserva>()))
            .Callback<BitacoraReserva>(_bitacora.Add)
            .ReturnsAsync((BitacoraReserva b) => b);

        _registroDa.Setup(d => d.Registrar(It.IsAny<RegistroDeUso>()))
            .ReturnsAsync((RegistroDeUso r) => r);

        // Registro que existe una vez entregada la reserva; también es el que se devuelve al armar la respuesta.
        DadoUnRegistroDeEntrega();

        _flujo = NuevoFlujo(_opciones);
    }

    private RegistroUsoFlujo NuevoFlujo(RecepcionOpciones opciones) => new(
        _reservaDa.Object, _bitacoraDa.Object, _registroDa.Object, _consultaDa.Object, _transaccion.Object,
        new ValidadorTransicionEstado(), opciones, new RelojDePrueba(new DateTimeOffset(Ahora, TimeSpan.Zero)));

    private void DadaUnaReserva(EstadoReserva estado, DateTime inicio)
    {
        var reserva = new Reserva
        {
            IdReserva = IdReserva,
            IdRecurso = IdRecurso,
            IdUsuarioSolicita = IdDuenio,
            FechaInicio = inicio,
            FechaFin = inicio.AddHours(1),
            Asistentes = 4,
            Estado = estado,
            Version = Version
        };

        _reservaDa.Setup(d => d.ObtenerReserva(IdReserva)).ReturnsAsync(reserva);
        _reservaDa.Setup(d => d.ActualizarEstado(IdReserva, It.IsAny<EstadoReserva>(), It.IsAny<byte[]?>()))
            .ReturnsAsync(reserva);
    }

    private void DadoUnRegistroDeEntrega()
    {
        var registro = new RegistroDeUso
        {
            IdRegistro = IdRegistro,
            IdReserva = IdReserva,
            IdUsuarioRecepcion = IdRecepcion,
            Entrega = Ahora,
            UsuarioRecepcion = new Usuario { IdUsuario = IdRecepcion, Nombre = "Recepción de Prueba" }
        };

        _registroDa.Setup(d => d.ObtenerPorReserva(IdReserva)).ReturnsAsync(registro);
        _registroDa.Setup(d => d.RegistrarDevolucion(
                IdRegistro, It.IsAny<DateTime>(), It.IsAny<EstadoDevolucion>(), It.IsAny<string?>(), It.IsAny<bool>()))
            .ReturnsAsync(registro);
    }

    private void VerificarQueNoSeCambioElEstado() =>
        _reservaDa.Verify(d => d.ActualizarEstado(It.IsAny<int>(), It.IsAny<EstadoReserva>(), It.IsAny<byte[]?>()), Times.Never);

    // ---------------- Entrega (HU-11) ----------------

    [Fact]
    public async Task RegistrarEntrega_ReservaAprobadaAlInicio_PasaAEnUsoYDevuelveElRegistro()
    {
        DadaUnaReserva(EstadoReserva.Aprobada, Ahora);

        var respuesta = await _flujo.RegistrarEntrega(IdRecepcion, IdReserva);

        _reservaDa.Verify(d => d.ActualizarEstado(IdReserva, EstadoReserva.EnUso, Version), Times.Once);
        Assert.Equal(IdRegistro, respuesta.IdRegistro);
        Assert.Equal("Recepción de Prueba", respuesta.UsuarioRecepcion);
    }

    [Fact]
    public async Task RegistrarEntrega_Exitosa_CreaElRegistroDeUsoConQuienYCuando()
    {
        DadaUnaReserva(EstadoReserva.Aprobada, Ahora.AddMinutes(-5));

        await _flujo.RegistrarEntrega(IdRecepcion, IdReserva);

        _registroDa.Verify(d => d.Registrar(It.Is<RegistroDeUso>(r =>
            r.IdReserva == IdReserva && r.IdUsuarioRecepcion == IdRecepcion && r.Entrega == Ahora)), Times.Once);
    }

    [Fact]
    public async Task RegistrarEntrega_Exitosa_RegistraEnBitacoraConElUsuarioDeRecepcion()
    {
        DadaUnaReserva(EstadoReserva.Aprobada, Ahora.AddMinutes(-5));

        await _flujo.RegistrarEntrega(IdRecepcion, IdReserva);

        var anotacion = Assert.Single(_bitacora);
        Assert.Equal(IdReserva, anotacion.IdReserva);
        Assert.Equal(IdRecepcion, anotacion.IdUsuario);
        Assert.Equal(EstadoReserva.Aprobada, anotacion.EstadoAnterior);
        Assert.Equal(EstadoReserva.EnUso, anotacion.EstadoNuevo);
        Assert.Equal("Entrega registrada", anotacion.Comentario);
        Assert.Equal(Ahora, anotacion.Fecha);
    }

    [Fact]
    public async Task RegistrarEntrega_JustoEnElLimiteDeLaTolerancia_SeAcepta()
    {
        // Inicio 09:45 + 15 minutos = 10:00 = ahora: el límite es inclusivo.
        DadaUnaReserva(EstadoReserva.Aprobada, Ahora.AddMinutes(-15));

        await _flujo.RegistrarEntrega(IdRecepcion, IdReserva);

        _reservaDa.Verify(d => d.ActualizarEstado(IdReserva, EstadoReserva.EnUso, Version), Times.Once);
    }

    [Fact]
    public async Task RegistrarEntrega_UnMinutoDespuesDeLaTolerancia_RechazaConHU11YNoCambiaNada()
    {
        DadaUnaReserva(EstadoReserva.Aprobada, Ahora.AddMinutes(-16));

        var error = await Assert.ThrowsAsync<ReglaNegocioException>(() => _flujo.RegistrarEntrega(IdRecepcion, IdReserva));

        Assert.Equal(RegistroUsoFlujo.CodigoEntrega, error.CodigoRegla);
        VerificarQueNoSeCambioElEstado();
        Assert.Empty(_bitacora);
        _registroDa.Verify(d => d.Registrar(It.IsAny<RegistroDeUso>()), Times.Never);
    }

    [Fact]
    public async Task RegistrarEntrega_AntesDeLaHoraDeInicio_RechazaConHU11()
    {
        DadaUnaReserva(EstadoReserva.Aprobada, Ahora.AddMinutes(1));

        var error = await Assert.ThrowsAsync<ReglaNegocioException>(() => _flujo.RegistrarEntrega(IdRecepcion, IdReserva));

        Assert.Equal(RegistroUsoFlujo.CodigoEntrega, error.CodigoRegla);
        VerificarQueNoSeCambioElEstado();
    }

    [Fact]
    public async Task RegistrarEntrega_LaToleranciaSaleDeLaConfiguracion()
    {
        // Con 30 minutos de tolerancia, una reserva que empezó hace 25 minutos todavía se puede entregar.
        var flujo = NuevoFlujo(new RecepcionOpciones { MinutosTolerancia = 30 });
        DadaUnaReserva(EstadoReserva.Aprobada, Ahora.AddMinutes(-25));

        await flujo.RegistrarEntrega(IdRecepcion, IdReserva);

        _reservaDa.Verify(d => d.ActualizarEstado(IdReserva, EstadoReserva.EnUso, Version), Times.Once);
    }

    [Theory]
    [InlineData(EstadoReserva.Pendiente)]
    [InlineData(EstadoReserva.Rechazada)]
    [InlineData(EstadoReserva.Cancelada)]
    [InlineData(EstadoReserva.EnUso)]
    [InlineData(EstadoReserva.Completada)]
    [InlineData(EstadoReserva.NoShow)]
    public async Task RegistrarEntrega_ReservaQueNoEstaAprobada_RechazaConRG01(EstadoReserva estado)
    {
        DadaUnaReserva(estado, Ahora);

        var error = await Assert.ThrowsAsync<ReglaNegocioException>(() => _flujo.RegistrarEntrega(IdRecepcion, IdReserva));

        Assert.Equal(ValidadorTransicionEstado.CodigoRegla, error.CodigoRegla);
        VerificarQueNoSeCambioElEstado();
    }

    [Fact]
    public async Task RegistrarEntrega_ReservaInexistente_LanzaNoEncontrado()
    {
        _reservaDa.Setup(d => d.ObtenerReserva(IdReserva)).ReturnsAsync((Reserva?)null);

        await Assert.ThrowsAsync<NoEncontradoException>(() => _flujo.RegistrarEntrega(IdRecepcion, IdReserva));
    }

    [Fact]
    public async Task RegistrarEntrega_LaReservaCambioMientrasTanto_PropagaElConflictoYNoCreaRegistro()
    {
        DadaUnaReserva(EstadoReserva.Aprobada, Ahora);
        _reservaDa.Setup(d => d.ActualizarEstado(IdReserva, EstadoReserva.EnUso, Version))
            .ThrowsAsync(new ConflictoException("La reserva fue modificada por otro usuario."));

        await Assert.ThrowsAsync<ConflictoException>(() => _flujo.RegistrarEntrega(IdRecepcion, IdReserva));

        _registroDa.Verify(d => d.Registrar(It.IsAny<RegistroDeUso>()), Times.Never);
        Assert.Empty(_bitacora);
    }

    // ---------------- Devolución (HU-12, RN-07) ----------------

    [Fact]
    public async Task RegistrarDevolucion_Conforme_CompletaLaReservaSinMarcarRevision()
    {
        DadaUnaReserva(EstadoReserva.EnUso, Ahora.AddHours(-1));

        await _flujo.RegistrarDevolucion(IdRecepcion, IdReserva, new DevolucionRegistrarDto { Estado = EstadoDevolucion.Conforme });

        _reservaDa.Verify(d => d.ActualizarEstado(IdReserva, EstadoReserva.Completada, Version), Times.Once);
        _registroDa.Verify(d => d.RegistrarDevolucion(IdRegistro, Ahora, EstadoDevolucion.Conforme, null, false), Times.Once);
        Assert.Equal("Devolución conforme", Assert.Single(_bitacora).Comentario);
    }

    [Theory]
    [InlineData(EstadoDevolucion.Danado, "Devolución dañada")]
    [InlineData(EstadoDevolucion.Incompleto, "Devolución incompleta")]
    public async Task RegistrarDevolucion_DanadoOIncompletoConObservacion_QuedaParaRevisionYSeAnotaEnBitacora(
        EstadoDevolucion estado, string textoEsperado)
    {
        DadaUnaReserva(EstadoReserva.EnUso, Ahora.AddHours(-1));

        await _flujo.RegistrarDevolucion(IdRecepcion, IdReserva,
            new DevolucionRegistrarDto { Estado = estado, Observacion = "  Falta el cable HDMI  " });

        // La observación se guarda sin espacios sobrantes y la devolución queda marcada para revisión.
        _registroDa.Verify(d => d.RegistrarDevolucion(IdRegistro, Ahora, estado, "Falta el cable HDMI", true), Times.Once);
        var anotacion = Assert.Single(_bitacora);
        Assert.Equal($"{textoEsperado}: Falta el cable HDMI", anotacion.Comentario);
        Assert.Equal(EstadoReserva.EnUso, anotacion.EstadoAnterior);
        Assert.Equal(EstadoReserva.Completada, anotacion.EstadoNuevo);
        Assert.Equal(IdRecepcion, anotacion.IdUsuario);
    }

    [Theory]
    [InlineData(EstadoDevolucion.Danado, null)]
    [InlineData(EstadoDevolucion.Danado, "")]
    [InlineData(EstadoDevolucion.Incompleto, "   ")]
    public async Task RegistrarDevolucion_DanadoOIncompletoSinObservacion_RechazaConHU12YNoCambiaNada(
        EstadoDevolucion estado, string? observacion)
    {
        DadaUnaReserva(EstadoReserva.EnUso, Ahora.AddHours(-1));

        var error = await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            _flujo.RegistrarDevolucion(IdRecepcion, IdReserva, new DevolucionRegistrarDto { Estado = estado, Observacion = observacion }));

        Assert.Equal(RegistroUsoFlujo.CodigoDevolucion, error.CodigoRegla);
        VerificarQueNoSeCambioElEstado();
        Assert.Empty(_bitacora);
    }

    [Theory]
    [InlineData(EstadoReserva.Pendiente)]
    [InlineData(EstadoReserva.Aprobada)]
    [InlineData(EstadoReserva.Rechazada)]
    [InlineData(EstadoReserva.Cancelada)]
    [InlineData(EstadoReserva.Completada)]
    [InlineData(EstadoReserva.NoShow)]
    public async Task RegistrarDevolucion_ReservaQueNoEstaEnUso_RechazaConRG01(EstadoReserva estado)
    {
        DadaUnaReserva(estado, Ahora.AddHours(-1));

        var error = await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            _flujo.RegistrarDevolucion(IdRecepcion, IdReserva, new DevolucionRegistrarDto { Estado = EstadoDevolucion.Conforme }));

        Assert.Equal(ValidadorTransicionEstado.CodigoRegla, error.CodigoRegla);
        VerificarQueNoSeCambioElEstado();
    }

    [Fact]
    public async Task RegistrarDevolucion_EnUsoPeroSinRegistroDeEntrega_LanzaNoEncontrado()
    {
        DadaUnaReserva(EstadoReserva.EnUso, Ahora.AddHours(-1));
        _registroDa.Setup(d => d.ObtenerPorReserva(IdReserva)).ReturnsAsync((RegistroDeUso?)null);

        await Assert.ThrowsAsync<NoEncontradoException>(() =>
            _flujo.RegistrarDevolucion(IdRecepcion, IdReserva, new DevolucionRegistrarDto { Estado = EstadoDevolucion.Conforme }));

        VerificarQueNoSeCambioElEstado();
    }

    [Fact]
    public async Task RegistrarDevolucion_ReservaInexistente_LanzaNoEncontrado()
    {
        _reservaDa.Setup(d => d.ObtenerReserva(IdReserva)).ReturnsAsync((Reserva?)null);

        await Assert.ThrowsAsync<NoEncontradoException>(() =>
            _flujo.RegistrarDevolucion(IdRecepcion, IdReserva, new DevolucionRegistrarDto { Estado = EstadoDevolucion.Conforme }));
    }

    [Fact]
    public async Task RegistrarDevolucion_ObservacionLarga_EnBitacoraNoSuperaLos500Caracteres()
    {
        DadaUnaReserva(EstadoReserva.EnUso, Ahora.AddHours(-1));

        await _flujo.RegistrarDevolucion(IdRecepcion, IdReserva,
            new DevolucionRegistrarDto { Estado = EstadoDevolucion.Danado, Observacion = new string('x', 500) });

        var comentario = Assert.Single(_bitacora).Comentario!;
        Assert.Equal(500, comentario.Length);
        Assert.StartsWith("Devolución dañada: ", comentario);
    }

    // ---------------- Listas de Recepción ----------------

    [Fact]
    public async Task ListarPendientesDeEntrega_PideLasAprobadasMasProximasPrimero()
    {
        _consultaDa.Setup(d => d.Listar(It.IsAny<ReservaConsulta>()))
            .ReturnsAsync((new List<Reserva>(), 0));

        await _flujo.ListarPendientesDeEntrega(new ReservaFiltroDto { Buscar = "sala", Pagina = 2, Tamano = 10 });

        _consultaDa.Verify(d => d.Listar(It.Is<ReservaConsulta>(c =>
            c.Estado == EstadoReserva.Aprobada && c.Ascendente && c.Buscar == "sala" && c.Pagina == 2 && c.Tamano == 10
            && c.IdSolicitante == null && c.IdAprobador == null)), Times.Once);
    }

    [Fact]
    public async Task ListarPendientesDeDevolucion_PideLasEnUso()
    {
        _consultaDa.Setup(d => d.Listar(It.IsAny<ReservaConsulta>()))
            .ReturnsAsync((new List<Reserva>(), 0));

        await _flujo.ListarPendientesDeDevolucion(new ReservaFiltroDto());

        _consultaDa.Verify(d => d.Listar(It.Is<ReservaConsulta>(c => c.Estado == EstadoReserva.EnUso)), Times.Once);
    }

    [Fact]
    public async Task ListarPendientesDeEntrega_NormalizaPaginaYTamano()
    {
        _consultaDa.Setup(d => d.Listar(It.IsAny<ReservaConsulta>()))
            .ReturnsAsync((new List<Reserva>(), 0));

        var pagina = await _flujo.ListarPendientesDeEntrega(new ReservaFiltroDto { Pagina = 0, Tamano = 500 });

        Assert.Equal(1, pagina.Pagina);
        Assert.Equal(50, pagina.Tamano);
    }

    // ---------------- Consulta del registro ----------------

    [Fact]
    public async Task ObtenerPorReserva_SinRegistro_LanzaNoEncontrado()
    {
        _registroDa.Setup(d => d.ObtenerPorReserva(IdReserva)).ReturnsAsync((RegistroDeUso?)null);

        await Assert.ThrowsAsync<NoEncontradoException>(() => _flujo.ObtenerPorReserva(IdReserva));
    }
}
