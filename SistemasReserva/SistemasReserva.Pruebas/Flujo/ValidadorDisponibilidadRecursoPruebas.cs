using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IBloqueoDA;
using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Modelos;
using Flujo.Implementaciones.Validadores;
using Moq;

namespace SistemasReserva.Pruebas.Flujo;

/// <summary>RN-02: dentro del horario, fuera de bloqueos y sin superar la capacidad.</summary>
public class ValidadorDisponibilidadRecursoPruebas
{
    private const int IdRecurso = 1;

    // 30/11/2026 es lunes; el recurso de prueba abre los lunes de 07:00 a 21:00 y tiene capacidad 10.
    private static readonly DateTime Lunes = new(2026, 11, 30);

    private readonly Mock<IRecursoDa> _recursoDa = new();
    private readonly Mock<IBloqueoDa> _bloqueoDa = new();
    private readonly ValidadorDisponibilidadRecurso _validador;

    public ValidadorDisponibilidadRecursoPruebas()
    {
        _recursoDa.Setup(d => d.ObtenerRecurso(IdRecurso)).ReturnsAsync(CrearRecurso());
        _bloqueoDa.Setup(d => d.ListarSolapados(IdRecurso, It.IsAny<DateTime>(), It.IsAny<DateTime>()))
            .ReturnsAsync([]);
        _validador = new ValidadorDisponibilidadRecurso(_recursoDa.Object, _bloqueoDa.Object);
    }

    private static Recurso CrearRecurso(bool activo = true) => new()
    {
        IdRecurso = IdRecurso,
        Codigo = "SALA-101",
        Nombre = "Sala de prueba",
        Capacidad = 10,
        Activo = activo,
        Horarios =
        [
            new HorarioRecurso
            {
                IdRecurso = IdRecurso,
                DiaSemana = DayOfWeek.Monday,
                HoraApertura = new TimeOnly(7, 0),
                HoraCierre = new TimeOnly(21, 0)
            }
        ]
    };

    [Theory]
    [InlineData(9, 11, 5)]
    [InlineData(7, 21, 10)] // exactamente en los límites de horario y capacidad
    public async Task Evaluar_DentroDeHorarioYCapacidadSinBloqueos_EstaDisponible(int horaInicio, int horaFin, int asistentes)
    {
        var resultado = await _validador.Evaluar(IdRecurso, Lunes.AddHours(horaInicio), Lunes.AddHours(horaFin), asistentes);

        Assert.True(resultado.Disponible);
        Assert.Null(resultado.Motivo);
    }

    [Fact]
    public async Task Evaluar_AsistentesSuperanCapacidad_NoDisponible()
    {
        var resultado = await _validador.Evaluar(IdRecurso, Lunes.AddHours(9), Lunes.AddHours(10), 11);

        Assert.False(resultado.Disponible);
        Assert.Contains("capacidad", resultado.Motivo);
    }

    [Fact]
    public async Task Evaluar_EmpiezaAntesDeLaApertura_NoDisponible()
    {
        var resultado = await _validador.Evaluar(IdRecurso, Lunes.AddHours(6), Lunes.AddHours(8), 2);

        Assert.False(resultado.Disponible);
        Assert.Contains("horario", resultado.Motivo);
    }

    [Fact]
    public async Task Evaluar_TerminaDespuesDelCierre_NoDisponible()
    {
        var resultado = await _validador.Evaluar(IdRecurso, Lunes.AddHours(20), Lunes.AddHours(22), 2);

        Assert.False(resultado.Disponible);
        Assert.Contains("horario", resultado.Motivo);
    }

    [Fact]
    public async Task Evaluar_DiaSinHorario_NoDisponible()
    {
        var domingo = Lunes.AddDays(-1);

        var resultado = await _validador.Evaluar(IdRecurso, domingo.AddHours(9), domingo.AddHours(10), 2);

        Assert.False(resultado.Disponible);
        Assert.Contains("no tiene horario", resultado.Motivo);
    }

    [Fact]
    public async Task Evaluar_SeSolapaConUnBloqueo_NoDisponible()
    {
        _bloqueoDa.Setup(d => d.ListarSolapados(IdRecurso, It.IsAny<DateTime>(), It.IsAny<DateTime>()))
            .ReturnsAsync([new Bloqueo { IdRecurso = IdRecurso, Inicio = Lunes.AddHours(8), Fin = Lunes.AddHours(12), Motivo = "Mantenimiento" }]);

        var resultado = await _validador.Evaluar(IdRecurso, Lunes.AddHours(10), Lunes.AddHours(11), 2);

        Assert.False(resultado.Disponible);
        Assert.Contains("Mantenimiento", resultado.Motivo);
    }

    [Fact]
    public async Task Evaluar_RecursoInactivo_NoDisponible()
    {
        _recursoDa.Setup(d => d.ObtenerRecurso(IdRecurso)).ReturnsAsync(CrearRecurso(activo: false));

        var resultado = await _validador.Evaluar(IdRecurso, Lunes.AddHours(9), Lunes.AddHours(10), 2);

        Assert.False(resultado.Disponible);
        Assert.Contains("inactivo", resultado.Motivo);
    }

    [Fact]
    public async Task Evaluar_FinAntesDelInicio_NoDisponible()
    {
        var resultado = await _validador.Evaluar(IdRecurso, Lunes.AddHours(11), Lunes.AddHours(10), 2);

        Assert.False(resultado.Disponible);
    }

    [Fact]
    public async Task Evaluar_RecursoInexistente_LanzaNoEncontrado()
    {
        await Assert.ThrowsAsync<NoEncontradoException>(() =>
            _validador.Evaluar(99, Lunes.AddHours(9), Lunes.AddHours(10), 2));
    }

    [Fact]
    public async Task Validar_NoDisponible_LanzaReglaNegocioConCodigoRN02()
    {
        var ex = await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            _validador.Validar(IdRecurso, Lunes.AddHours(9), Lunes.AddHours(10), 50));

        Assert.Equal("RN-02", ex.CodigoRegla);
    }

    [Fact]
    public async Task Validar_Disponible_NoLanza()
    {
        var ex = await Record.ExceptionAsync(() =>
            _validador.Validar(IdRecurso, Lunes.AddHours(9), Lunes.AddHours(10), 5));

        Assert.Null(ex);
    }
}
