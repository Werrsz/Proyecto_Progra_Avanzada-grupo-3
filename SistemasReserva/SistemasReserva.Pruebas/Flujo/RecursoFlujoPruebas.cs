using Abstracciones.DTOs.Recurso;
using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Interfaces.Flujo.IValidadores;
using Abstracciones.Modelos;
using Flujo.Implementaciones.RecursoFlujo;
using Moq;

namespace SistemasReserva.Pruebas.Flujo;

public class RecursoFlujoPruebas
{
    private readonly Mock<IRecursoDa> _recursoDa = new();
    private readonly Mock<IValidadorAprobacion> _validadorAprobacion = new();
    private readonly RecursoFlujo _flujo;

    public RecursoFlujoPruebas()
    {
        _flujo = new RecursoFlujo(_recursoDa.Object, _validadorAprobacion.Object, new Mock<IValidadorDesactivacionRecurso>().Object);
    }

    private static RecursoCrearDto NuevoRecurso() => new()
    {
        Codigo = "SALA-300",
        Nombre = "Sala 300",
        Tipo = TipoRecurso.Sala,
        Capacidad = 10,
        RequiereAprobacion = true,
        IdAprobadores = [2]
    };

    [Fact]
    public async Task CrearRecurso_CodigoDuplicado_LanzaConflictoYNoGuarda()
    {
        _recursoDa.Setup(d => d.ExisteCodigo("SALA-300", null)).ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictoException>(() => _flujo.CrearRecurso(NuevoRecurso()));
        _recursoDa.Verify(d => d.CrearRecurso(It.IsAny<Recurso>()), Times.Never);
    }

    [Fact]
    public async Task CrearRecurso_FallaRN09_NoGuarda()
    {
        _validadorAprobacion
            .Setup(v => v.ValidarResponsables(true, It.IsAny<IReadOnlyCollection<int>>()))
            .ThrowsAsync(new ReglaNegocioException("RN-09", "Sin aprobador"));

        await Assert.ThrowsAsync<ReglaNegocioException>(() => _flujo.CrearRecurso(NuevoRecurso()));
        _recursoDa.Verify(d => d.CrearRecurso(It.IsAny<Recurso>()), Times.Never);
    }

    [Fact]
    public async Task CrearRecurso_DatosValidos_GuardaConSusAprobadores()
    {
        _recursoDa.Setup(d => d.CrearRecurso(It.IsAny<Recurso>()))
            .ReturnsAsync((Recurso r) => { r.IdRecurso = 20; return r; });
        _recursoDa.Setup(d => d.ObtenerRecurso(20))
            .ReturnsAsync(new Recurso { IdRecurso = 20, Codigo = "SALA-300", Nombre = "Sala 300", Capacidad = 10 });

        var respuesta = await _flujo.CrearRecurso(NuevoRecurso());

        Assert.Equal(20, respuesta.IdRecurso);
        _recursoDa.Verify(d => d.CrearRecurso(It.Is<Recurso>(r =>
            r.Aprobadores.Count == 1 && r.Aprobadores[0].IdUsuario == 2)), Times.Once);
    }
}
