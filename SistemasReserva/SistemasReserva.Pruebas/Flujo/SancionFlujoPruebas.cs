using Abstracciones.DTOs.Sancion;
using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IRegistroUsoDA;
using Abstracciones.Interfaces.DA.ISancionDA;
using Abstracciones.Modelos;
using Flujo.Implementaciones.SancionFlujo;
using Moq;
using SistemasReserva.Pruebas.Apoyo;

namespace SistemasReserva.Pruebas.Flujo;

/// <summary>Sanción manual (RN-07, HU-15): validaciones, vínculo con el registro de uso y levantamiento anticipado.</summary>
public class SancionFlujoPruebas
{
    private const int IdAdmin = 1;
    private const int IdUsuario = 3;
    private const int IdRegistro = 7;
    private const int IdSancion = 50;

    private static readonly DateTime Ahora = new(2026, 12, 15, 10, 0, 0, DateTimeKind.Utc);

    private readonly Mock<ISancionDa> _sancionDa = new();
    private readonly Mock<IRegistroUsoDa> _registroDa = new();
    private readonly SancionFlujo _flujo;
    private Sancion? _creada;

    public SancionFlujoPruebas()
    {
        _sancionDa.Setup(d => d.Crear(It.IsAny<Sancion>()))
            .Callback<Sancion>(s => { s.IdSancion = IdSancion; _creada = s; })
            .ReturnsAsync((Sancion s) => s);
        _sancionDa.Setup(d => d.Obtener(IdSancion)).ReturnsAsync(() => _creada ?? UnaSancion());

        _flujo = new SancionFlujo(_sancionDa.Object, _registroDa.Object, new RelojDePrueba(new DateTimeOffset(Ahora)));
    }

    private static RegistroDeUso UnRegistro(bool requiereRevision = true) => new()
    {
        IdRegistro = IdRegistro,
        IdReserva = 100,
        RequiereRevision = requiereRevision,
        EstadoDevolucion = requiereRevision ? EstadoDevolucion.Danado : EstadoDevolucion.Conforme,
        Reserva = new Reserva { IdReserva = 100, IdUsuarioSolicita = IdUsuario }
    };

    private static Sancion UnaSancion() => new()
    {
        IdSancion = IdSancion, IdSancionado = IdUsuario, Tipo = TipoSancion.Manual, Motivo = "Proyector dañado",
        FechaInicio = Ahora, FechaFin = Ahora.AddDays(5), Activo = true,
        Sancionado = new Usuario { IdUsuario = IdUsuario, Nombre = "Usuario de Prueba" }
    };

    private static SancionCrearDto Dto(string motivo = "  Proyector dañado  ", int dias = 5) =>
        new() { IdRegistro = IdRegistro, Motivo = motivo, DuracionDias = dias };

    // ---------------- Crear ----------------

    [Fact]
    public async Task CrearManual_DevolucionDanada_CreaSancionLigadaAlRegistroYAlAdministrador()
    {
        _registroDa.Setup(d => d.ObtenerPorId(IdRegistro)).ReturnsAsync(UnRegistro());

        var respuesta = await _flujo.CrearManual(IdAdmin, Dto());

        Assert.NotNull(_creada);
        Assert.Equal(IdUsuario, _creada.IdSancionado);       // el solicitante de la reserva
        Assert.Equal(IdAdmin, _creada.IdSancionador);        // quién la creó
        Assert.Equal(IdRegistro, _creada.IdRegistro);        // ligada al registro de uso
        Assert.Equal(TipoSancion.Manual, _creada.Tipo);
        Assert.Equal("Proyector dañado", _creada.Motivo);
        Assert.Equal(Ahora, _creada.FechaInicio);
        Assert.Equal(Ahora.AddDays(5), _creada.FechaFin);
        Assert.True(_creada.Activo);
        Assert.Equal(EstadoSancion.Activa, respuesta.Estado);
    }

    [Fact]
    public async Task CrearManual_DevolucionConforme_LanzaReglaRN07()
    {
        _registroDa.Setup(d => d.ObtenerPorId(IdRegistro)).ReturnsAsync(UnRegistro(requiereRevision: false));

        var ex = await Assert.ThrowsAsync<ReglaNegocioException>(() => _flujo.CrearManual(IdAdmin, Dto()));

        Assert.Equal("RN-07", ex.CodigoRegla);
        _sancionDa.Verify(d => d.Crear(It.IsAny<Sancion>()), Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CrearManual_SinMotivo_LanzaRegla(string motivo)
    {
        await Assert.ThrowsAsync<ReglaNegocioException>(() => _flujo.CrearManual(IdAdmin, Dto(motivo)));

        _sancionDa.Verify(d => d.Crear(It.IsAny<Sancion>()), Times.Never);
    }

    [Fact]
    public async Task CrearManual_DuracionMenorAUnDia_LanzaRegla()
    {
        await Assert.ThrowsAsync<ReglaNegocioException>(() => _flujo.CrearManual(IdAdmin, Dto(dias: 0)));
    }

    [Fact]
    public async Task CrearManual_RegistroInexistente_LanzaNoEncontrado()
    {
        _registroDa.Setup(d => d.ObtenerPorId(IdRegistro)).ReturnsAsync((RegistroDeUso?)null);

        await Assert.ThrowsAsync<NoEncontradoException>(() => _flujo.CrearManual(IdAdmin, Dto()));
    }

    [Fact]
    public async Task CrearManual_RegistroYaSancionado_LanzaConflicto()
    {
        _registroDa.Setup(d => d.ObtenerPorId(IdRegistro)).ReturnsAsync(UnRegistro());
        _sancionDa.Setup(d => d.ExistePorRegistro(IdRegistro)).ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictoException>(() => _flujo.CrearManual(IdAdmin, Dto()));

        _sancionDa.Verify(d => d.Crear(It.IsAny<Sancion>()), Times.Never);
    }

    // ---------------- Levantar ----------------

    [Fact]
    public async Task Levantar_SancionActiva_RegistraQuienYCuando()
    {
        _sancionDa.Setup(d => d.Levantar(IdSancion, IdAdmin, Ahora)).ReturnsAsync(true);

        await _flujo.Levantar(IdAdmin, IdSancion);

        _sancionDa.Verify(d => d.Levantar(IdSancion, IdAdmin, Ahora), Times.Once);
    }

    [Fact]
    public async Task Levantar_SancionYaNoActiva_LanzaConflicto()
    {
        _sancionDa.Setup(d => d.Levantar(IdSancion, IdAdmin, Ahora)).ReturnsAsync(false);

        await Assert.ThrowsAsync<ConflictoException>(() => _flujo.Levantar(IdAdmin, IdSancion));
    }

    [Fact]
    public async Task Levantar_SancionInexistente_LanzaNoEncontrado()
    {
        _sancionDa.Setup(d => d.Obtener(99)).ReturnsAsync((Sancion?)null);

        await Assert.ThrowsAsync<NoEncontradoException>(() => _flujo.Levantar(IdAdmin, 99));
    }

    // ---------------- Estado mostrado ----------------

    [Fact]
    public async Task Obtener_SancionConFechaFinPasada_SeMuestraVencidaAunqueSigaMarcadaActiva()
    {
        var sancion = UnaSancion();
        sancion.FechaFin = Ahora.AddMinutes(-1);
        _sancionDa.Setup(d => d.Obtener(IdSancion)).ReturnsAsync(sancion);
        _creada = null;

        var respuesta = await _flujo.Obtener(IdSancion);

        Assert.Equal(EstadoSancion.Vencida, respuesta.Estado);
    }
}
