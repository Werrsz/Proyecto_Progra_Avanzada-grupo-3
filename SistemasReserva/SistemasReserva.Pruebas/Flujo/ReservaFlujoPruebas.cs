using Abstracciones.DTOs.Reserva;
using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IBitacoraReservaDA;
using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Interfaces.DA.IReservaDA;
using Abstracciones.Interfaces.DA.ITransaccionDA;
using Abstracciones.Interfaces.Flujo.IValidadores;
using Abstracciones.Modelos;
using Flujo.Implementaciones.ReservaFlujo;
using Moq;

namespace SistemasReserva.Pruebas.Flujo;

/// <summary>Crear reserva: orquestación de RN-02, RN-03 y RN-01, estado inicial y bitácora (RG-02).</summary>
public class ReservaFlujoPruebas
{
    private const int IdRecurso = 1;
    private const int IdUsuario = 3;
    private const int IdReserva = 100;

    // "Hoy" es martes 24/11/2026 a las 10:00; la reserva de las pruebas es el lunes 30/11/2026.
    private static readonly DateTime Lunes = new(2026, 11, 30);

    private readonly Mock<IReservaDa> _reservaDa = new();
    private readonly Mock<IBitacoraReservaDa> _bitacoraDa = new();
    private readonly Mock<IRecursoDa> _recursoDa = new();
    private readonly Mock<ITransaccionDa> _transaccion = new();
    private readonly Mock<IValidadorDisponibilidadRecurso> _disponibilidad = new();
    private readonly Mock<IValidadorLimitesReserva> _limites = new();
    private readonly Mock<IValidadorSolapamientoReserva> _solapamiento = new();
    private readonly ReservaFlujo _flujo;

    public ReservaFlujoPruebas()
    {
        // La transacción de prueba simplemente ejecuta la operación.
        _transaccion.Setup(t => t.Ejecutar(It.IsAny<Func<Task<int>>>()))
            .Returns((Func<Task<int>> operacion) => operacion());

        _recursoDa.Setup(d => d.ObtenerRecurso(IdRecurso)).ReturnsAsync(CrearRecurso());
        _reservaDa.Setup(d => d.CrearReserva(It.IsAny<Reserva>()))
            .ReturnsAsync((Reserva r) => { r.IdReserva = IdReserva; return r; });
        _reservaDa.Setup(d => d.ObtenerReserva(IdReserva)).ReturnsAsync(CrearReservaGuardada());

        _flujo = new ReservaFlujo(
            _reservaDa.Object, _bitacoraDa.Object, _recursoDa.Object, _transaccion.Object,
            _disponibilidad.Object, _limites.Object, _solapamiento.Object,
            Mock.Of<IValidadorSancionActiva>(),
            new RelojFijo(new DateTimeOffset(2026, 11, 24, 10, 0, 0, TimeSpan.Zero)));
    }

    private static Recurso CrearRecurso(bool requiereAprobacion = false) => new()
    {
        IdRecurso = IdRecurso,
        Codigo = "SALA-101",
        Nombre = "Sala de prueba",
        Tipo = TipoRecurso.Sala,
        Capacidad = 10,
        RequiereAprobacion = requiereAprobacion
    };

    private static Reserva CrearReservaGuardada(int idUsuarioSolicita = IdUsuario) => new()
    {
        IdReserva = IdReserva,
        IdRecurso = IdRecurso,
        IdUsuarioSolicita = idUsuarioSolicita,
        FechaInicio = Lunes.AddHours(9),
        FechaFin = Lunes.AddHours(10),
        Asistentes = 4,
        Estado = EstadoReserva.Aprobada,
        Recurso = CrearRecurso(),
        Usuario = new Usuario { IdUsuario = idUsuarioSolicita, Nombre = "Usuario de Prueba" },
        Version = [1, 2, 3]
    };

    private static ReservaCrearDto NuevaReserva() => new()
    {
        IdRecurso = IdRecurso,
        Inicio = Lunes.AddHours(9),
        Fin = Lunes.AddHours(10),
        Asistentes = 4,
        Motivo = "  Estudio en grupo  "
    };

    // ---------------- Estado inicial y bitácora ----------------

    [Fact]
    public async Task CrearReserva_RecursoSinAprobacion_QuedaAprobadaYSeRegistraEnBitacora()
    {
        var respuesta = await _flujo.CrearReserva(IdUsuario, NuevaReserva());

        _reservaDa.Verify(d => d.CrearReserva(It.Is<Reserva>(r =>
            r.Estado == EstadoReserva.Aprobada &&
            r.IdUsuarioSolicita == IdUsuario &&
            r.IdRecurso == IdRecurso &&
            r.Motivo == "Estudio en grupo")), Times.Once);

        // RG-02: la creación queda en la bitácora, sin estado anterior.
        _bitacoraDa.Verify(d => d.Registrar(It.Is<BitacoraReserva>(b =>
            b.IdReserva == IdReserva &&
            b.IdUsuario == IdUsuario &&
            b.EstadoAnterior == null &&
            b.EstadoNuevo == EstadoReserva.Aprobada)), Times.Once);

        Assert.Equal(IdReserva, respuesta.IdReserva);
        Assert.Equal("Usuario de Prueba", respuesta.UsuarioNombre);
    }

    [Fact]
    public async Task CrearReserva_RecursoQueRequiereAprobacion_QuedaPendiente()
    {
        _recursoDa.Setup(d => d.ObtenerRecurso(IdRecurso)).ReturnsAsync(CrearRecurso(requiereAprobacion: true));

        await _flujo.CrearReserva(IdUsuario, NuevaReserva());

        _reservaDa.Verify(d => d.CrearReserva(It.Is<Reserva>(r => r.Estado == EstadoReserva.Pendiente)), Times.Once);
        _bitacoraDa.Verify(d => d.Registrar(It.Is<BitacoraReserva>(b => b.EstadoNuevo == EstadoReserva.Pendiente)), Times.Once);
    }

    // ---------------- Rechazos: no se guarda nada ----------------

    [Fact]
    public async Task CrearReserva_InicioEnElPasado_LanzaReglaYNoAbreTransaccion()
    {
        var dto = NuevaReserva();
        dto.Inicio = new DateTime(2026, 11, 24, 9, 0, 0); // una hora antes de "ahora"
        dto.Fin = new DateTime(2026, 11, 24, 11, 0, 0);

        await Assert.ThrowsAsync<ReglaNegocioException>(() => _flujo.CrearReserva(IdUsuario, dto));

        _transaccion.Verify(t => t.Ejecutar(It.IsAny<Func<Task<int>>>()), Times.Never);
        _reservaDa.Verify(d => d.CrearReserva(It.IsAny<Reserva>()), Times.Never);
    }

    [Fact]
    public async Task CrearReserva_RecursoInexistente_LanzaNoEncontrado()
    {
        var dto = NuevaReserva();
        dto.IdRecurso = 99;

        await Assert.ThrowsAsync<NoEncontradoException>(() => _flujo.CrearReserva(IdUsuario, dto));

        _reservaDa.Verify(d => d.CrearReserva(It.IsAny<Reserva>()), Times.Never);
    }

    [Fact]
    public async Task CrearReserva_FallaRN02_NoGuardaNiRegistraBitacora()
    {
        _disponibilidad
            .Setup(v => v.Validar(IdRecurso, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>()))
            .ThrowsAsync(new ReglaNegocioException("RN-02", "Fuera de horario"));

        await Assert.ThrowsAsync<ReglaNegocioException>(() => _flujo.CrearReserva(IdUsuario, NuevaReserva()));

        _reservaDa.Verify(d => d.CrearReserva(It.IsAny<Reserva>()), Times.Never);
        _bitacoraDa.Verify(d => d.Registrar(It.IsAny<BitacoraReserva>()), Times.Never);
    }

    [Fact]
    public async Task CrearReserva_FallaRN03_NoGuardaNiRegistraBitacora()
    {
        _limites
            .Setup(v => v.Validar(IdUsuario, TipoRecurso.Sala, It.IsAny<DateTime>(), It.IsAny<DateTime>()))
            .ThrowsAsync(new ReglaNegocioException("RN-03", "Máximo semanal"));

        await Assert.ThrowsAsync<ReglaNegocioException>(() => _flujo.CrearReserva(IdUsuario, NuevaReserva()));

        _reservaDa.Verify(d => d.CrearReserva(It.IsAny<Reserva>()), Times.Never);
        _bitacoraDa.Verify(d => d.Registrar(It.IsAny<BitacoraReserva>()), Times.Never);
    }

    [Fact]
    public async Task CrearReserva_FallaRN01_LanzaConflictoYNoGuarda()
    {
        _solapamiento
            .Setup(v => v.Validar(IdRecurso, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int?>()))
            .ThrowsAsync(new ReservaSolapadaException("RN-01: choque"));

        await Assert.ThrowsAsync<ReservaSolapadaException>(() => _flujo.CrearReserva(IdUsuario, NuevaReserva()));

        _reservaDa.Verify(d => d.CrearReserva(It.IsAny<Reserva>()), Times.Never);
        _bitacoraDa.Verify(d => d.Registrar(It.IsAny<BitacoraReserva>()), Times.Never);
    }

    // ---------------- Concurrencia (RG-04) ----------------

    [Fact]
    public async Task CrearReserva_BloqueaElRecursoAntesDeValidarYGuardar()
    {
        var orden = new List<string>();

        _reservaDa.Setup(d => d.BloquearRecurso(IdRecurso))
            .Callback(() => orden.Add("bloqueo")).Returns(Task.CompletedTask);
        _disponibilidad
            .Setup(v => v.Validar(IdRecurso, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int>()))
            .Callback(() => orden.Add("RN-02")).Returns(Task.CompletedTask);
        _limites
            .Setup(v => v.Validar(IdUsuario, TipoRecurso.Sala, It.IsAny<DateTime>(), It.IsAny<DateTime>()))
            .Callback(() => orden.Add("RN-03")).Returns(Task.CompletedTask);
        _solapamiento
            .Setup(v => v.Validar(IdRecurso, It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int?>()))
            .Callback(() => orden.Add("RN-01")).Returns(Task.CompletedTask);
        _reservaDa.Setup(d => d.CrearReserva(It.IsAny<Reserva>()))
            .Callback<Reserva>(_ => orden.Add("guardar"))
            .ReturnsAsync((Reserva r) => { r.IdReserva = IdReserva; return r; });

        await _flujo.CrearReserva(IdUsuario, NuevaReserva());

        // Los rechazos 400 van antes que el 409 del solapamiento, y todo después de bloquear el recurso.
        Assert.Equal(new[] { "bloqueo", "RN-02", "RN-03", "RN-01", "guardar" }, orden);
    }

    // ---------------- Consultar ----------------

    [Fact]
    public async Task ObtenerReserva_ReservaPropia_LaDevuelve()
    {
        var respuesta = await _flujo.ObtenerReserva(IdUsuario, puedeVerTodas: false, IdReserva);

        Assert.Equal(IdReserva, respuesta.IdReserva);
        Assert.Equal(Convert.ToBase64String(new byte[] { 1, 2, 3 }), respuesta.Version);
    }

    [Fact]
    public async Task ObtenerReserva_SinVersionAsignada_NoFalla()
    {
        // Una reserva que aún no pasó por la base de datos no tiene versión (rowversion): el mapeo no debe fallar.
        var reserva = CrearReservaGuardada();
        reserva.Version = null!;
        _reservaDa.Setup(d => d.ObtenerReserva(IdReserva)).ReturnsAsync(reserva);

        var respuesta = await _flujo.ObtenerReserva(IdUsuario, puedeVerTodas: false, IdReserva);

        Assert.Equal(string.Empty, respuesta.Version);
    }

    [Fact]
    public async Task ObtenerReserva_DeOtroUsuarioSinPrivilegios_LanzaAccesoDenegado()
    {
        await Assert.ThrowsAsync<AccesoDenegadoException>(() =>
            _flujo.ObtenerReserva(idUsuarioSolicitante: 99, puedeVerTodas: false, IdReserva));
    }

    [Fact]
    public async Task ObtenerReserva_DeOtroUsuarioConPrivilegios_LaDevuelve()
    {
        var respuesta = await _flujo.ObtenerReserva(idUsuarioSolicitante: 99, puedeVerTodas: true, IdReserva);

        Assert.Equal(IdReserva, respuesta.IdReserva);
    }

    [Fact]
    public async Task ObtenerReserva_Inexistente_LanzaNoEncontrado()
    {
        await Assert.ThrowsAsync<NoEncontradoException>(() => _flujo.ObtenerReserva(IdUsuario, true, 999));
    }

    // ---------------- Bitácora ----------------

    [Fact]
    public async Task ObtenerBitacora_ReservaInexistente_LanzaNoEncontrado()
    {
        await Assert.ThrowsAsync<NoEncontradoException>(() => _flujo.ObtenerBitacora(999));
    }

    [Fact]
    public async Task ObtenerBitacora_RegistroSinUsuario_SeMuestraComoSistema()
    {
        _bitacoraDa.Setup(d => d.ListarPorReserva(IdReserva)).ReturnsAsync(
        [
            new BitacoraReserva
            {
                IdBitacora = 1, IdReserva = IdReserva, IdUsuario = IdUsuario,
                Usuario = new Usuario { Nombre = "Usuario de Prueba" },
                EstadoAnterior = null, EstadoNuevo = EstadoReserva.Aprobada, Comentario = "Reserva creada"
            },
            new BitacoraReserva
            {
                IdBitacora = 2, IdReserva = IdReserva, IdUsuario = null,
                EstadoAnterior = EstadoReserva.Aprobada, EstadoNuevo = EstadoReserva.NoShow, Comentario = "No se registró la entrega"
            }
        ]);

        var bitacora = await _flujo.ObtenerBitacora(IdReserva);

        Assert.Equal(2, bitacora.Count);
        Assert.Equal("Usuario de Prueba", bitacora[0].Usuario);
        Assert.Equal("Sistema", bitacora[1].Usuario);
    }

    /// <summary>Reloj de prueba: fija "ahora" para que los casos de fecha pasada no dependan del día en que se corre la prueba.</summary>
    private sealed class RelojFijo(DateTimeOffset ahora) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => ahora;

        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }
}
