using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IReservaDA;
using Abstracciones.Opciones;
using Flujo.Implementaciones.Validadores;
using Moq;

namespace SistemasReserva.Pruebas.Flujo;

/// <summary>RN-03: límite de reservas activas por semana y duración máxima por tipo de recurso.</summary>
public class ValidadorLimitesReservaPruebas
{
    private const int IdUsuario = 3;

    // 30/11/2026 es lunes.
    private static readonly DateTime Lunes = new(2026, 11, 30);

    private readonly Mock<IReservaDa> _reservaDa = new();

    // Valores por defecto: Sala 4 h, Laboratorio 3 h, EquipoAudiovisual 8 h. Aquí el límite semanal es 3.
    private readonly ReservasOpciones _opciones = new() { MaxActivasPorSemana = 3 };

    private ValidadorLimitesReserva CrearValidador(int reservasActivas = 0)
    {
        _reservaDa.Setup(d => d.ContarActivas(IdUsuario, It.IsAny<DateTime>(), It.IsAny<DateTime>()))
            .ReturnsAsync(reservasActivas);
        return new ValidadorLimitesReserva(_reservaDa.Object, _opciones);
    }

    // ---------------- Duración máxima ----------------

    [Theory]
    [InlineData(TipoRecurso.Sala, 4)]
    [InlineData(TipoRecurso.Laboratorio, 3)]
    [InlineData(TipoRecurso.EquipoAudiovisual, 8)]
    public async Task Validar_DuracionIgualAlMaximoDelTipo_NoLanza(TipoRecurso tipo, int horas)
    {
        var validador = CrearValidador();

        var ex = await Record.ExceptionAsync(() =>
            validador.Validar(IdUsuario, tipo, Lunes.AddHours(8), Lunes.AddHours(8 + horas)));

        Assert.Null(ex);
    }

    [Theory]
    [InlineData(TipoRecurso.Sala, 5)]
    [InlineData(TipoRecurso.Laboratorio, 4)]
    [InlineData(TipoRecurso.EquipoAudiovisual, 9)]
    public async Task Validar_DuracionExcedeElMaximoDelTipo_LanzaRN03ConLasHorasPermitidas(TipoRecurso tipo, int horas)
    {
        var validador = CrearValidador();

        var ex = await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            validador.Validar(IdUsuario, tipo, Lunes.AddHours(8), Lunes.AddHours(8 + horas)));

        Assert.Equal("RN-03", ex.CodigoRegla);
        Assert.Contains("horas", ex.Message);
    }

    [Fact]
    public async Task Validar_DuracionMaximaSeTomaDeLaConfiguracion()
    {
        _opciones.DuracionMaximaHoras[TipoRecurso.Sala] = 2;
        var validador = CrearValidador();

        await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            validador.Validar(IdUsuario, TipoRecurso.Sala, Lunes.AddHours(8), Lunes.AddHours(11)));
    }

    // ---------------- Límite semanal ----------------

    [Fact]
    public async Task Validar_ConCupoEnLaSemana_NoLanza()
    {
        var validador = CrearValidador(reservasActivas: 2); // máximo 3

        var ex = await Record.ExceptionAsync(() =>
            validador.Validar(IdUsuario, TipoRecurso.Sala, Lunes.AddHours(8), Lunes.AddHours(10)));

        Assert.Null(ex);
    }

    [Fact]
    public async Task Validar_SemanaLlena_LanzaRN03ConElMaximo()
    {
        var validador = CrearValidador(reservasActivas: 3);

        var ex = await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            validador.Validar(IdUsuario, TipoRecurso.Sala, Lunes.AddHours(8), Lunes.AddHours(10)));

        Assert.Equal("RN-03", ex.CodigoRegla);
        Assert.Contains("máximo de 3", ex.Message);
    }

    [Fact]
    public async Task Validar_LimiteSemanalSeTomaDeLaConfiguracion()
    {
        _opciones.MaxActivasPorSemana = 1;
        var validador = CrearValidador(reservasActivas: 1);

        await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            validador.Validar(IdUsuario, TipoRecurso.Sala, Lunes.AddHours(8), Lunes.AddHours(10)));
    }

    [Fact]
    public async Task Validar_CuentaLasReservasDeLunesADomingoDeLaSemanaDeLaReserva()
    {
        var miercoles = Lunes.AddDays(2);
        var validador = CrearValidador();

        await validador.Validar(IdUsuario, TipoRecurso.Sala, miercoles.AddHours(8), miercoles.AddHours(10));

        _reservaDa.Verify(d => d.ContarActivas(IdUsuario, Lunes, Lunes.AddDays(7)), Times.Once);
    }

    [Fact]
    public async Task Validar_DuracionExcedida_NoConsultaElLimiteSemanal()
    {
        var validador = CrearValidador();

        await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            validador.Validar(IdUsuario, TipoRecurso.Sala, Lunes.AddHours(8), Lunes.AddHours(14)));

        _reservaDa.Verify(d => d.ContarActivas(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>()), Times.Never);
    }

    // ---------------- Semana de lunes a domingo ----------------

    [Theory]
    [InlineData(2026, 11, 30, 2026, 11, 30)] // lunes
    [InlineData(2026, 12, 2, 2026, 11, 30)]  // miércoles
    [InlineData(2026, 12, 6, 2026, 11, 30)]  // domingo: pertenece a la semana que empezó el lunes anterior
    [InlineData(2026, 12, 7, 2026, 12, 7)]   // el lunes siguiente abre otra semana
    public void InicioDeSemana_DevuelveElLunesDeEsaSemana(int anio, int mes, int dia, int anioLunes, int mesLunes, int diaLunes)
    {
        var resultado = ValidadorLimitesReserva.InicioDeSemana(new DateTime(anio, mes, dia, 15, 30, 0));

        Assert.Equal(new DateTime(anioLunes, mesLunes, diaLunes), resultado);
    }
}
