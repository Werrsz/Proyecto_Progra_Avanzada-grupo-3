using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.Flujo.IValidadores;
using Flujo.Implementaciones.Validadores;

namespace SistemasReserva.Pruebas.Flujo;

/// <summary>RG-01: transiciones de estado permitidas.</summary>
public class ValidadorTransicionEstadoPruebas
{
    private readonly ValidadorTransicionEstado _validador = new();

    [Theory]
    [InlineData(EstadoReserva.Pendiente, EstadoReserva.Aprobada)]
    [InlineData(EstadoReserva.Pendiente, EstadoReserva.Rechazada)]
    [InlineData(EstadoReserva.Pendiente, EstadoReserva.Cancelada)]
    [InlineData(EstadoReserva.Aprobada, EstadoReserva.EnUso)]
    [InlineData(EstadoReserva.Aprobada, EstadoReserva.Cancelada)]
    [InlineData(EstadoReserva.Aprobada, EstadoReserva.NoShow)]
    [InlineData(EstadoReserva.EnUso, EstadoReserva.Completada)]
    public void Validar_TransicionPermitida_NoLanza(EstadoReserva actual, EstadoReserva nuevo)
    {
        var ex = Record.Exception(() => _validador.Validar(actual, nuevo));

        Assert.Null(ex);
    }

    [Theory]
    [InlineData(EstadoReserva.Pendiente, EstadoReserva.EnUso)]
    [InlineData(EstadoReserva.Pendiente, EstadoReserva.Completada)]
    [InlineData(EstadoReserva.Aprobada, EstadoReserva.Rechazada)]
    [InlineData(EstadoReserva.EnUso, EstadoReserva.Cancelada)]
    [InlineData(EstadoReserva.Rechazada, EstadoReserva.Aprobada)]
    [InlineData(EstadoReserva.Cancelada, EstadoReserva.Pendiente)]
    [InlineData(EstadoReserva.Completada, EstadoReserva.EnUso)]
    [InlineData(EstadoReserva.NoShow, EstadoReserva.Aprobada)]
    public void Validar_TransicionNoPermitida_LanzaReglaNegocioRG01(EstadoReserva actual, EstadoReserva nuevo)
    {
        var ex = Assert.Throws<ReglaNegocioException>(() => _validador.Validar(actual, nuevo));

        Assert.Equal("RG-01", ex.CodigoRegla);
    }
}