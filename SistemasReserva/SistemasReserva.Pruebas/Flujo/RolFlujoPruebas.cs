using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IRolDA;
using Flujo.Implementaciones.RolFlujo;
using Moq;

namespace SistemasReserva.Pruebas.Flujo;

public class RolFlujoPruebas
{
    private readonly Mock<IRolDa> _rolDa = new();

    [Fact]
    public async Task EliminarRol_ConUsuariosAsignados_LanzaConflictoYNoElimina()
    {
        _rolDa.Setup(d => d.TieneUsuarios(1)).ReturnsAsync(true);
        var flujo = new RolFlujo(_rolDa.Object);

        await Assert.ThrowsAsync<ConflictoException>(() => flujo.EliminarRol(1));
        _rolDa.Verify(d => d.EliminarRol(It.IsAny<int>()), Times.Never);
    }
}
