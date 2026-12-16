using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IBloqueoDA;
using Abstracciones.Interfaces.DA.IHorarioRecursoDA;
using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Interfaces.DA.IReservaConsultaDA;
using Abstracciones.Modelos;
using Flujo.Implementaciones.CalendarioFlujo;
using Moq;
using SistemasReserva.Pruebas.Apoyo;

namespace SistemasReserva.Pruebas.Flujo;

/// <summary>HU-19: calendario semanal de ocupación (solo recursos activos, rango lunes-domingo, ocupadas y bloqueos).</summary>
public class CalendarioFlujoPruebas
{
    private readonly Mock<IRecursoDa> _recursoDa = new();
    private readonly Mock<IHorarioRecursoDa> _horarioDa = new();
    private readonly Mock<IBloqueoDa> _bloqueoDa = new();
    private readonly Mock<IReservaConsultaDa> _consultaDa = new();
    private readonly CalendarioFlujo _flujo;

    public CalendarioFlujoPruebas()
    {
        _flujo = new CalendarioFlujo(
            _recursoDa.Object, _horarioDa.Object, _bloqueoDa.Object, _consultaDa.Object,
            new RelojDePrueba(new DateTimeOffset(2026, 12, 16, 10, 0, 0, TimeSpan.Zero)));
    }

    [Fact]
    public async Task ObtenerSemana_RecursoInactivo_LanzaReglaNegocio()
    {
        _recursoDa.Setup(d => d.ObtenerRecurso(1)).ReturnsAsync(new Recurso { IdRecurso = 1, Activo = false });

        await Assert.ThrowsAsync<ReglaNegocioException>(() => _flujo.ObtenerSemana(1, null));
    }

    [Fact]
    public async Task ObtenerSemana_RecursoActivo_CalculaLunesADomingoYCombinaOcupados()
    {
        _recursoDa.Setup(d => d.ObtenerRecurso(1)).ReturnsAsync(new Recurso
        {
            IdRecurso = 1, Codigo = "SALA-101", Nombre = "Sala 101", Activo = true
        });
        _horarioDa.Setup(d => d.ListarPorRecurso(1)).ReturnsAsync([
            new HorarioRecurso { DiaSemana = DayOfWeek.Monday, HoraApertura = new TimeOnly(8, 0), HoraCierre = new TimeOnly(18, 0) }
        ]);
        _consultaDa.Setup(d => d.ListarOcupadasEnRango(1, It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync([
            new Reserva { FechaInicio = new DateTime(2026, 12, 16, 9, 0, 0), FechaFin = new DateTime(2026, 12, 16, 11, 0, 0), Estado = EstadoReserva.Aprobada }
        ]);
        _bloqueoDa.Setup(d => d.ListarPorRecurso(1)).ReturnsAsync([
            new Bloqueo { Inicio = new DateTime(2026, 12, 17, 14, 0, 0), Fin = new DateTime(2026, 12, 17, 16, 0, 0), Motivo = "Mantenimiento" }
        ]);

        var semana = await _flujo.ObtenerSemana(1, new DateOnly(2026, 12, 16));

        Assert.Equal(new DateOnly(2026, 12, 14), semana.Lunes);
        Assert.Equal(new DateOnly(2026, 12, 20), semana.Domingo);
        Assert.Single(semana.Horarios);
        Assert.Equal(2, semana.Ocupados.Count);
        Assert.Contains(semana.Ocupados, b => b.Tipo == "Reserva");
        Assert.Contains(semana.Ocupados, b => b.Tipo == "Bloqueo" && b.Titulo == "Mantenimiento");
    }
}
