using Abstracciones.Enums;
using Abstracciones.Interfaces.DA.ISancionDA;
using Abstracciones.Modelos;
using Abstracciones.Opciones;
using Flujo.Implementaciones.TareaSancionesFlujo;
using Moq;
using SistemasReserva.Pruebas.Apoyo;

namespace SistemasReserva.Pruebas.Flujo;

/// <summary>Sanciones automáticas (RN-06, HU-14): N ausencias en D días, X días de sanción, sin duplicados, y vencimiento.</summary>
public class TareaSancionesFlujoPruebas
{
    private const int IdUsuario = 3;

    // "Ahora" es martes 15/12/2026 10:00 (la hora local del reloj de prueba es UTC).
    private static readonly DateTime Ahora = new(2026, 12, 15, 10, 0, 0, DateTimeKind.Utc);

    private readonly Mock<ISancionDa> _sancionDa = new();
    private readonly List<Sancion> _creadas = [];
    private readonly TareaSancionesFlujo _flujo;

    public TareaSancionesFlujoPruebas()
    {
        _sancionDa.Setup(d => d.Crear(It.IsAny<Sancion>()))
            .Callback<Sancion>(_creadas.Add)
            .ReturnsAsync((Sancion s) => s);

        _flujo = new TareaSancionesFlujo(
            _sancionDa.Object,
            new SancionesOpciones { AusenciasParaSancion = 3, VentanaDias = 30, DiasSancion = 7 },
            new RelojDePrueba(new DateTimeOffset(Ahora)));
    }

    private void DadasAusencias(int cantidad) =>
        _sancionDa.Setup(d => d.ContarAusencias(IdUsuario, It.IsAny<DateTime>())).ReturnsAsync(cantidad);

    // ---------------- Crear ----------------

    [Fact]
    public async Task CrearSancionAutomatica_NAusenciasEnLaVentana_CreaSancionPorXDiasDelSistema()
    {
        DadasAusencias(3);

        var creada = await _flujo.CrearSancionAutomatica(IdUsuario);

        Assert.True(creada);
        var sancion = Assert.Single(_creadas);
        Assert.Equal(IdUsuario, sancion.IdSancionado);
        Assert.Null(sancion.IdSancionador);            // nulo = Sistema
        Assert.Null(sancion.IdRegistro);
        Assert.Equal(TipoSancion.Automatica, sancion.Tipo);
        Assert.Equal(Ahora, sancion.FechaInicio);
        Assert.Equal(Ahora.AddDays(7), sancion.FechaFin);
        Assert.True(sancion.Activo);
        Assert.Contains("3 ausencias en 30 días", sancion.Motivo);
    }

    [Fact]
    public async Task CrearSancionAutomatica_CuentaLasAusenciasDeLosUltimosDDias()
    {
        DadasAusencias(3);

        await _flujo.CrearSancionAutomatica(IdUsuario);

        _sancionDa.Verify(d => d.ContarAusencias(IdUsuario, Ahora.AddDays(-30)), Times.Once);
    }

    [Fact]
    public async Task CrearSancionAutomatica_MenosDeNAusencias_NoCreaNada()
    {
        DadasAusencias(2);

        Assert.False(await _flujo.CrearSancionAutomatica(IdUsuario));
        Assert.Empty(_creadas);
    }

    [Fact]
    public async Task CrearSancionAutomatica_YaTieneUnaActiva_NoCreaOtra()
    {
        DadasAusencias(5);
        _sancionDa.Setup(d => d.ObtenerActiva(IdUsuario, Ahora))
            .ReturnsAsync(new Sancion { IdSancion = 1, Activo = true, FechaFin = Ahora.AddDays(2) });

        Assert.False(await _flujo.CrearSancionAutomatica(IdUsuario));
        Assert.Empty(_creadas);
    }

    [Fact]
    public async Task CrearSancionAutomatica_SoloCuentaAusenciasPosterioresALaUltimaSancion()
    {
        // La última sanción empezó hace 10 días: las ausencias anteriores ya se sancionaron.
        var inicioUltima = Ahora.AddDays(-10);
        _sancionDa.Setup(d => d.ObtenerUltimaAutomatica(IdUsuario))
            .ReturnsAsync(new Sancion { IdSancion = 1, Tipo = TipoSancion.Automatica, FechaInicio = inicioUltima, FechaFin = inicioUltima.AddDays(7) });
        DadasAusencias(1);

        Assert.False(await _flujo.CrearSancionAutomatica(IdUsuario));

        _sancionDa.Verify(d => d.ContarAusencias(IdUsuario, inicioUltima), Times.Once);
    }

    [Fact]
    public async Task ObtenerUsuariosConAusencias_PideNAusenciasDesdeLaVentana()
    {
        _sancionDa.Setup(d => d.ListarUsuariosConAusencias(Ahora.AddDays(-30), 3, Ahora)).ReturnsAsync([IdUsuario]);

        var ids = await _flujo.ObtenerUsuariosConAusencias();

        Assert.Equal([IdUsuario], ids);
    }

    // ---------------- Vencimiento ----------------

    [Fact]
    public async Task VencerSancion_DelegaEnElDaConLaHoraActual()
    {
        _sancionDa.Setup(d => d.Vencer(9, Ahora)).ReturnsAsync(true);

        Assert.True(await _flujo.VencerSancion(9));
    }

    [Fact]
    public async Task VencerSancion_SiYaNoEstabaActiva_DevuelveFalse()
    {
        _sancionDa.Setup(d => d.Vencer(9, Ahora)).ReturnsAsync(false);

        Assert.False(await _flujo.VencerSancion(9));
    }

    [Fact]
    public async Task ObtenerSancionesVencidas_PideLasQueLlegaronASuFechaFin()
    {
        _sancionDa.Setup(d => d.ListarVencidas(Ahora)).ReturnsAsync([4, 5]);

        Assert.Equal([4, 5], await _flujo.ObtenerSancionesVencidas());
    }
}
