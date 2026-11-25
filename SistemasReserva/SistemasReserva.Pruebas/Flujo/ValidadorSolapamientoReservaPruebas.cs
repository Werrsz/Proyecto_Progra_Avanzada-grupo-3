using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IReservaDA;
using Abstracciones.Modelos;
using Flujo.Implementaciones.Validadores;
using Moq;

namespace SistemasReserva.Pruebas.Flujo;

/// <summary>RN-01: no se solapa con una reserva Aprobada o EnUso del mismo recurso.</summary>
public class ValidadorSolapamientoReservaPruebas
{
    private const int IdRecurso = 1;

    // 30/11/2026 es lunes.
    private static readonly DateTime Lunes = new(2026, 11, 30);

    private readonly Mock<IReservaDa> _reservaDa = new();
    private readonly ValidadorSolapamientoReserva _validador;

    public ValidadorSolapamientoReservaPruebas()
    {
        _validador = new ValidadorSolapamientoReserva(_reservaDa.Object);
        ExistenReservas();
    }

    /// <summary>Define las reservas Aprobadas del recurso ese lunes, como (id, horaInicio, horaFin).</summary>
    private void ExistenReservas(params (int Id, int Inicio, int Fin)[] reservas) =>
        _reservaDa.Setup(d => d.ListarBloqueantesDelDia(IdRecurso, Lunes))
            .ReturnsAsync(reservas.Select(r => new Reserva
            {
                IdReserva = r.Id,
                IdRecurso = IdRecurso,
                FechaInicio = Lunes.AddHours(r.Inicio),
                FechaFin = Lunes.AddHours(r.Fin),
                Estado = EstadoReserva.Aprobada
            }).ToList());

    [Fact]
    public async Task Validar_SinReservasEseDia_NoLanza()
    {
        var ex = await Record.ExceptionAsync(() => _validador.Validar(IdRecurso, Lunes.AddHours(9), Lunes.AddHours(10)));

        Assert.Null(ex);
    }

    // Reserva existente de 10:00 a 12:00.
    [Theory]
    [InlineData(9, 11)]  // se cruza al inicio
    [InlineData(11, 13)] // se cruza al final
    [InlineData(10, 12)] // mismo horario
    [InlineData(9, 13)]  // la nueva cubre a la existente
    [InlineData(10, 11)] // la nueva queda dentro de la existente
    public async Task Validar_HorarioSeSolapa_LanzaReservaSolapada(int inicio, int fin)
    {
        ExistenReservas((1, 10, 12));

        await Assert.ThrowsAsync<ReservaSolapadaException>(() =>
            _validador.Validar(IdRecurso, Lunes.AddHours(inicio), Lunes.AddHours(fin)));
    }

    // Terminar y empezar a la misma hora no es solapamiento.
    [Theory]
    [InlineData(8, 10)]  // termina justo cuando empieza la existente
    [InlineData(12, 14)] // empieza justo cuando termina la existente
    [InlineData(7, 9)]   // completamente antes
    public async Task Validar_HorarioAdyacenteOSeparado_NoLanza(int inicio, int fin)
    {
        ExistenReservas((1, 10, 12));

        var ex = await Record.ExceptionAsync(() =>
            _validador.Validar(IdRecurso, Lunes.AddHours(inicio), Lunes.AddHours(fin)));

        Assert.Null(ex);
    }

    [Fact]
    public async Task Validar_VariasReservasYSoloUnaChoca_LanzaConflicto()
    {
        ExistenReservas((1, 8, 9), (2, 14, 16));

        await Assert.ThrowsAsync<ReservaSolapadaException>(() =>
            _validador.Validar(IdRecurso, Lunes.AddHours(15), Lunes.AddHours(17)));
    }

    [Fact]
    public async Task Validar_ExcluyendoLaPropiaReserva_NoLanza()
    {
        // RG-05: al aprobar se revalida el solapamiento, y la reserva no puede chocar consigo misma.
        ExistenReservas((7, 10, 12));

        var ex = await Record.ExceptionAsync(() =>
            _validador.Validar(IdRecurso, Lunes.AddHours(10), Lunes.AddHours(12), excluirIdReserva: 7));

        Assert.Null(ex);
    }

    [Fact]
    public async Task Validar_Solapamiento_EsConflictoYMencionaLaRegla()
    {
        ExistenReservas((1, 10, 12));

        var ex = await Assert.ThrowsAsync<ReservaSolapadaException>(() =>
            _validador.Validar(IdRecurso, Lunes.AddHours(11), Lunes.AddHours(13)));

        Assert.IsAssignableFrom<ConflictoException>(ex); // el manejador global lo traduce a 409
        Assert.Contains("RN-01", ex.Message);
    }

    [Fact]
    public async Task Validar_ConsultaLasReservasDelDiaDeLaNuevaReserva()
    {
        await _validador.Validar(IdRecurso, Lunes.AddHours(9), Lunes.AddHours(10));

        _reservaDa.Verify(d => d.ListarBloqueantesDelDia(IdRecurso, Lunes), Times.Once);
    }
}
