using System.Text;
using Abstracciones.DTOs.Reporte;
using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IReporteDA;
using Abstracciones.Modelos.Reportes;
using Abstracciones.Opciones;
using Flujo.Implementaciones.ReporteFlujo;
using Flujo.Reportes;
using Moq;
using SistemasReserva.Pruebas.Apoyo;

namespace SistemasReserva.Pruebas.Flujo;

/// <summary>Reportes CSV (HU-17): UTF-8 con BOM, encabezados sin datos, filtro por fechas y escape de valores.</summary>
public class ReportesCsvPruebas
{
    private static readonly byte[] Bom = [0xEF, 0xBB, 0xBF];
    private static readonly DateTimeOffset Ahora = new(2026, 12, 15, 10, 0, 0, TimeSpan.Zero);

    private readonly Mock<IReporteDa> _da = new();
    private readonly ReporteFlujo _flujo;

    public ReportesCsvPruebas() =>
        _flujo = new ReporteFlujo(_da.Object, new ReportesOpciones { Separador = ";" }, new RelojDePrueba(Ahora));

    private static string Texto(byte[] contenido) => new UTF8Encoding(false).GetString(contenido, 3, contenido.Length - 3);

    // ---------------- GeneradorCsv ----------------

    [Fact]
    public void Generar_EmpiezaConBomUtf8()
    {
        var bytes = GeneradorCsv.Generar(';', ["A"], []);

        Assert.Equal(Bom, bytes[..3]);
    }

    [Fact]
    public void Generar_SinFilas_TraeSoloLosEncabezados()
    {
        var bytes = GeneradorCsv.Generar(';', ["Usuario", "Total"], []);

        Assert.Equal("Usuario;Total\r\n", Texto(bytes));
    }

    [Fact]
    public void Generar_EscapaSeparadorComillasYSaltosDeLinea()
    {
        var bytes = GeneradorCsv.Generar(';', ["Nombre"], [["Ana; \"la\" jefa"], ["Dos\nlíneas"]]);

        Assert.Equal("Nombre\r\n\"Ana; \"\"la\"\" jefa\"\r\n\"Dos\nlíneas\"\r\n", Texto(bytes));
    }

    [Fact]
    public void Generar_ProtegeContraInyeccionDeFormulas()
    {
        var bytes = GeneradorCsv.Generar(';', ["Nombre"], [["=SUMA(A1:A9)"], ["+54"], ["@cmd"]]);

        Assert.Equal("Nombre\r\n'=SUMA(A1:A9)\r\n'+54\r\n'@cmd\r\n", Texto(bytes));
    }

    [Fact]
    public void Generar_ConPuntoYComa_UsaComaDecimalYSiNoSi()
    {
        var bytes = GeneradorCsv.Generar(';', ["Horas", "Activa", "Nulo"], [[2.5m, true, null]]);

        Assert.Equal("Horas;Activa;Nulo\r\n2,5;Sí;\r\n", Texto(bytes));
    }

    [Fact]
    public void Generar_ConComa_UsaPuntoDecimal()
    {
        var bytes = GeneradorCsv.Generar(',', ["Horas"], [[2.5m]]);

        Assert.Equal("Horas\r\n2.5\r\n", Texto(bytes));
    }

    // ---------------- ReporteFlujo ----------------

    [Fact]
    public async Task Ocupacion_SinDatos_DevuelveSoloEncabezadosConBomYNombreConFecha()
    {
        _da.Setup(d => d.OcupacionPorPeriodo(null, null)).ReturnsAsync([]);

        var archivo = await _flujo.OcupacionPorPeriodo(new ReporteFiltroDto());

        Assert.Equal("reporte-ocupacion-20261215.csv", archivo.NombreArchivo);
        Assert.Equal(Bom, archivo.Contenido[..3]);
        Assert.Equal("Código;Recurso;Tipo;Reservas;Completadas;Ausencias (NoShow);Horas reservadas\r\n", Texto(archivo.Contenido));
    }

    [Fact]
    public async Task Ocupacion_ConDatos_ConvierteTipoYHoras()
    {
        _da.Setup(d => d.OcupacionPorPeriodo(null, null)).ReturnsAsync(
            [new OcupacionRecursoFila { Codigo = "AV-1", Nombre = "Proyector", Tipo = "EquipoAudiovisual", TotalReservas = 4, Completadas = 3, NoShow = 1, HorasReservadas = 6.5m }]);

        var archivo = await _flujo.OcupacionPorPeriodo(new ReporteFiltroDto());

        Assert.EndsWith("AV-1;Proyector;Equipo audiovisual;4;3;1;6,5\r\n", Texto(archivo.Contenido));
    }

    [Fact]
    public async Task Filtro_HastaEsInclusivo_SeEnviaElInicioDelDiaSiguiente()
    {
        _da.Setup(d => d.ReservasPorUsuario(new DateTime(2026, 12, 1), new DateTime(2026, 12, 16))).ReturnsAsync([]);

        await _flujo.ReservasPorUsuario(new ReporteFiltroDto { Desde = new DateOnly(2026, 12, 1), Hasta = new DateOnly(2026, 12, 15) });

        _da.Verify(d => d.ReservasPorUsuario(new DateTime(2026, 12, 1), new DateTime(2026, 12, 16)), Times.Once);
    }

    [Fact]
    public async Task Filtro_DesdePosteriorAHasta_LanzaReglaHU17()
    {
        var ex = await Assert.ThrowsAsync<ReglaNegocioException>(() => _flujo.RecursosMasSolicitados(
            new ReporteFiltroDto { Desde = new DateOnly(2026, 12, 20), Hasta = new DateOnly(2026, 12, 1) }));

        Assert.Equal("HU-17", ex.CodigoRegla);
    }

    [Fact]
    public async Task AusenciasYSanciones_PasaLaHoraActualParaSaberSiHaySancionActiva()
    {
        _da.Setup(d => d.AusenciasYSanciones(null, null, Ahora.UtcDateTime))
            .ReturnsAsync([new AusenciasSancionesFila("Ana", "ana@x.cr", 3, 1, 0, true)]);

        var archivo = await _flujo.AusenciasYSanciones(new ReporteFiltroDto());

        Assert.EndsWith("Ana;ana@x.cr;3;1;0;Sí\r\n", Texto(archivo.Contenido));
    }

    [Fact]
    public async Task RecursosMasSolicitados_ConvierteElTipoDelEnum()
    {
        _da.Setup(d => d.RecursosMasSolicitados(null, null))
            .ReturnsAsync([new RecursoSolicitadoFila("SALA-1", "Sala 1", TipoRecurso.Sala, 9, 12.25)]);

        var archivo = await _flujo.RecursosMasSolicitados(new ReporteFiltroDto());

        Assert.EndsWith("SALA-1;Sala 1;Sala;9;12,25\r\n", Texto(archivo.Contenido));
    }
}
