using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.ISancionDA;
using Abstracciones.Modelos;
using Flujo.Implementaciones.Validadores;
using Moq;
using SistemasReserva.Pruebas.Apoyo;

namespace SistemasReserva.Pruebas.Flujo;

/// <summary>RN-06: un usuario con una sanción activa no puede reservar (403).</summary>
public class ValidadorSancionActivaPruebas
{
    private static readonly DateTime Ahora = new(2026, 12, 15, 10, 0, 0, DateTimeKind.Utc);

    private readonly Mock<ISancionDa> _sancionDa = new();
    private readonly ValidadorSancionActiva _validador;

    public ValidadorSancionActivaPruebas() =>
        _validador = new ValidadorSancionActiva(_sancionDa.Object, new RelojDePrueba(new DateTimeOffset(Ahora)));

    [Fact]
    public async Task Validar_SinSancionActiva_NoLanza()
    {
        _sancionDa.Setup(d => d.ObtenerActiva(3, Ahora)).ReturnsAsync((Sancion?)null);

        await _validador.Validar(3);
    }

    [Fact]
    public async Task Validar_ConSancionActiva_LanzaAccesoDenegadoConMotivoYFecha()
    {
        _sancionDa.Setup(d => d.ObtenerActiva(3, Ahora)).ReturnsAsync(new Sancion
        {
            IdSancion = 1, IdSancionado = 3, Tipo = TipoSancion.Automatica,
            Motivo = "3 ausencias en 30 días", FechaInicio = Ahora.AddDays(-1), FechaFin = Ahora.AddDays(6), Activo = true
        });

        var ex = await Assert.ThrowsAsync<AccesoDenegadoException>(() => _validador.Validar(3));

        Assert.Contains("3 ausencias en 30 días", ex.Message);
        Assert.Contains("21/12/2026", ex.Message);
    }
}
