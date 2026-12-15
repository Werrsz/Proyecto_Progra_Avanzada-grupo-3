using Abstracciones.DTOs.Recurso;
using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Interfaces.DA.IReservaSeguimientoDA;
using Abstracciones.Interfaces.Flujo.IValidadores;
using Abstracciones.Modelos;
using Flujo.Implementaciones.RecursoFlujo;
using Flujo.Implementaciones.Validadores;
using Moq;
using SistemasReserva.Pruebas.Apoyo;

namespace SistemasReserva.Pruebas.Flujo;

/// <summary>RN-09 del anteproyecto: desactivar un recurso con reservas activas futuras exige confirmación.</summary>
public class ValidadorDesactivacionRecursoPruebas
{
    private const int IdRecurso = 1;
    private static readonly DateTime Ahora = new(2026, 11, 30, 10, 0, 0);

    private readonly Mock<IReservaSeguimientoDa> _seguimientoDa = new();
    private readonly ValidadorDesactivacionRecurso _validador;

    public ValidadorDesactivacionRecursoPruebas()
    {
        _validador = new ValidadorDesactivacionRecurso(
            _seguimientoDa.Object, new RelojDePrueba(new DateTimeOffset(Ahora, TimeSpan.Zero)));
    }

    private void DadasReservasFuturas(int cantidad) =>
        _seguimientoDa.Setup(d => d.ContarActivasFuturasDeRecurso(IdRecurso, It.IsAny<DateTime>())).ReturnsAsync(cantidad);

    [Fact]
    public async Task Validar_SinReservasActivasFuturas_NoPideConfirmacion()
    {
        DadasReservasFuturas(0);

        await _validador.Validar(IdRecurso, confirmado: false);
    }

    [Fact]
    public async Task Validar_ConReservasFuturasSinConfirmar_PideConfirmacionConLaCantidad()
    {
        DadasReservasFuturas(3);

        var error = await Assert.ThrowsAsync<ConfirmacionRequeridaException>(() => _validador.Validar(IdRecurso, confirmado: false));

        Assert.Equal(3, error.ReservasAfectadas);
        Assert.Contains("3 reservas activas futuras", error.Message);
    }

    [Fact]
    public async Task Validar_ConUnaReservaFutura_ElMensajeVaEnSingular()
    {
        DadasReservasFuturas(1);

        var error = await Assert.ThrowsAsync<ConfirmacionRequeridaException>(() => _validador.Validar(IdRecurso, confirmado: false));

        Assert.Contains("1 reserva activa futura", error.Message);
    }

    [Fact]
    public async Task Validar_ConReservasFuturasYConfirmacion_Permite()
    {
        DadasReservasFuturas(3);

        await _validador.Validar(IdRecurso, confirmado: true);
    }

    [Fact]
    public async Task Validar_CuentaLasReservasFuturasDesdeAhora()
    {
        DadasReservasFuturas(0);

        await _validador.Validar(IdRecurso, confirmado: false);

        _seguimientoDa.Verify(d => d.ContarActivasFuturasDeRecurso(IdRecurso, Ahora), Times.Once);
    }

    [Fact]
    public void ConfirmacionRequerida_EsUnConflicto_ParaQueElManejadorGlobalLaResponda409()
    {
        Assert.IsAssignableFrom<ConflictoException>(new ConfirmacionRequeridaException("x", 1));
    }
}

/// <summary>RecursoFlujo.ModificarRecurso: cuándo se aplica la confirmación de RN-09.</summary>
public class RecursoFlujoDesactivacionPruebas
{
    private const int IdRecurso = 1;

    private readonly Mock<IRecursoDa> _recursoDa = new();
    private readonly Mock<IValidadorAprobacion> _validadorAprobacion = new();
    private readonly Mock<IValidadorDesactivacionRecurso> _validadorDesactivacion = new();
    private readonly RecursoFlujo _flujo;

    public RecursoFlujoDesactivacionPruebas()
    {
        _flujo = new RecursoFlujo(_recursoDa.Object, _validadorAprobacion.Object, _validadorDesactivacion.Object);
    }

    private void DadoUnRecurso(bool activo)
    {
        var recurso = new Recurso { IdRecurso = IdRecurso, Codigo = "SALA-1", Nombre = "Sala 1", Capacidad = 10, Activo = activo };
        _recursoDa.Setup(d => d.ObtenerRecurso(IdRecurso)).ReturnsAsync(recurso);
        _recursoDa.Setup(d => d.ModificarRecurso(IdRecurso, It.IsAny<Recurso>())).ReturnsAsync(recurso);
    }

    private static RecursoActualizarDto Cambio(bool activo, bool confirmar = false) => new()
    {
        Codigo = "SALA-1",
        Nombre = "Sala 1",
        Tipo = TipoRecurso.Sala,
        Capacidad = 10,
        Activo = activo,
        ConfirmarDesactivacion = confirmar
    };

    [Fact]
    public async Task ModificarRecurso_DesactivarUnRecursoActivo_PasaPorLaValidacionDeRN09()
    {
        DadoUnRecurso(activo: true);

        await _flujo.ModificarRecurso(IdRecurso, Cambio(activo: false));

        _validadorDesactivacion.Verify(v => v.Validar(IdRecurso, false), Times.Once);
        _recursoDa.Verify(d => d.ModificarRecurso(IdRecurso, It.IsAny<Recurso>()), Times.Once);
    }

    [Fact]
    public async Task ModificarRecurso_DesactivarConfirmando_LeAvisaAlValidadorQueYaSeConfirmo()
    {
        DadoUnRecurso(activo: true);

        await _flujo.ModificarRecurso(IdRecurso, Cambio(activo: false, confirmar: true));

        _validadorDesactivacion.Verify(v => v.Validar(IdRecurso, true), Times.Once);
    }

    [Fact]
    public async Task ModificarRecurso_FaltaConfirmacion_NoGuardaElCambio()
    {
        DadoUnRecurso(activo: true);
        _validadorDesactivacion.Setup(v => v.Validar(IdRecurso, false))
            .ThrowsAsync(new ConfirmacionRequeridaException("Confirme la desactivación.", 2));

        await Assert.ThrowsAsync<ConfirmacionRequeridaException>(() => _flujo.ModificarRecurso(IdRecurso, Cambio(activo: false)));

        _recursoDa.Verify(d => d.ModificarRecurso(It.IsAny<int>(), It.IsAny<Recurso>()), Times.Never);
    }

    [Theory]
    [InlineData(true, true)]   // sigue activo
    [InlineData(false, false)] // ya estaba inactivo
    [InlineData(false, true)]  // se reactiva
    public async Task ModificarRecurso_SinPasarDeActivoAInactivo_NoSeValidaLaDesactivacion(bool estabaActivo, bool quedaActivo)
    {
        DadoUnRecurso(estabaActivo);

        await _flujo.ModificarRecurso(IdRecurso, Cambio(quedaActivo));

        _validadorDesactivacion.Verify(v => v.Validar(It.IsAny<int>(), It.IsAny<bool>()), Times.Never);
    }

    [Fact]
    public async Task ModificarRecurso_RecursoInexistente_LanzaNoEncontrado()
    {
        _recursoDa.Setup(d => d.ObtenerRecurso(IdRecurso)).ReturnsAsync((Recurso?)null);

        await Assert.ThrowsAsync<NoEncontradoException>(() => _flujo.ModificarRecurso(IdRecurso, Cambio(activo: false)));
    }
}
