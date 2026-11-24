using Abstracciones.Constantes;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IRecursoAprobadorDA;
using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Interfaces.DA.IUsuarioDA;
using Abstracciones.Modelos;
using Flujo.Implementaciones.Validadores;
using Moq;

namespace SistemasReserva.Pruebas.Flujo;

/// <summary>RN-09: un recurso con aprobación necesita al menos un aprobador responsable con rol Aprobador.</summary>
public class ValidadorAprobacionPruebas
{
    private const int IdAprobador = 2;
    private const int IdUsuarioComun = 3;
    private const int IdAprobadorInactivo = 5;
    private const int IdRecurso = 10;

    private readonly Mock<IUsuarioDa> _usuarioDa = new();
    private readonly Mock<IRecursoDa> _recursoDa = new();
    private readonly Mock<IRecursoAprobadorDa> _recursoAprobadorDa = new();
    private readonly ValidadorAprobacion _validador;

    public ValidadorAprobacionPruebas()
    {
        _usuarioDa.Setup(d => d.ObtenerUsuario(IdAprobador)).ReturnsAsync(Usuario(IdAprobador, Roles.Aprobador));
        _usuarioDa.Setup(d => d.ObtenerUsuario(IdUsuarioComun)).ReturnsAsync(Usuario(IdUsuarioComun, Roles.Usuario));
        _usuarioDa.Setup(d => d.ObtenerUsuario(IdAprobadorInactivo)).ReturnsAsync(Usuario(IdAprobadorInactivo, Roles.Aprobador, activo: false));
        _recursoDa.Setup(d => d.ObtenerRecurso(IdRecurso)).ReturnsAsync(new Recurso { IdRecurso = IdRecurso, RequiereAprobacion = true });

        _validador = new ValidadorAprobacion(_usuarioDa.Object, _recursoDa.Object, _recursoAprobadorDa.Object);
    }

    private static Usuario Usuario(int id, string rol, bool activo = true) => new()
    {
        IdUsuario = id,
        Nombre = $"Usuario {id}",
        Activo = activo,
        Rol = new Rol { Nombre = rol }
    };

    [Fact]
    public async Task ValidarResponsables_RequiereAprobacionSinAprobadores_LanzaRN09()
    {
        var ex = await Assert.ThrowsAsync<ReglaNegocioException>(() => _validador.ValidarResponsables(true, []));

        Assert.Equal("RN-09", ex.CodigoRegla);
    }

    [Fact]
    public async Task ValidarResponsables_NoRequiereAprobacionSinAprobadores_NoLanza()
    {
        Assert.Null(await Record.ExceptionAsync(() => _validador.ValidarResponsables(false, [])));
    }

    [Fact]
    public async Task ValidarResponsables_ConAprobadorValido_NoLanza()
    {
        Assert.Null(await Record.ExceptionAsync(() => _validador.ValidarResponsables(true, [IdAprobador])));
    }

    [Fact]
    public async Task ValidarResponsables_UsuarioSinRolAprobador_LanzaRN09()
    {
        var ex = await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            _validador.ValidarResponsables(true, [IdAprobador, IdUsuarioComun]));

        Assert.Equal("RN-09", ex.CodigoRegla);
        Assert.Contains(Roles.Aprobador, ex.Message);
    }

    [Fact]
    public async Task ValidarResponsables_AprobadorDesactivado_LanzaRN09()
    {
        await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            _validador.ValidarResponsables(true, [IdAprobadorInactivo]));
    }

    [Fact]
    public async Task ValidarResponsables_UsuarioInexistente_LanzaNoEncontrado()
    {
        await Assert.ThrowsAsync<NoEncontradoException>(() => _validador.ValidarResponsables(true, [999]));
    }

    [Fact]
    public async Task ValidarRecursoConAprobacion_SinResponsablesAsignados_LanzaRN09()
    {
        _recursoAprobadorDa.Setup(d => d.Contar(IdRecurso)).ReturnsAsync(0);

        await Assert.ThrowsAsync<ReglaNegocioException>(() => _validador.ValidarRecursoConAprobacion(IdRecurso, true));
    }

    [Fact]
    public async Task ValidarRetiro_UltimoAprobadorDeRecursoConAprobacion_LanzaRN09()
    {
        _recursoAprobadorDa.Setup(d => d.Contar(IdRecurso)).ReturnsAsync(1);

        var ex = await Assert.ThrowsAsync<ReglaNegocioException>(() => _validador.ValidarRetiro(IdRecurso, IdAprobador));

        Assert.Equal("RN-09", ex.CodigoRegla);
    }

    [Fact]
    public async Task ValidarRetiro_QuedanOtrosAprobadores_NoLanza()
    {
        _recursoAprobadorDa.Setup(d => d.Contar(IdRecurso)).ReturnsAsync(2);

        Assert.Null(await Record.ExceptionAsync(() => _validador.ValidarRetiro(IdRecurso, IdAprobador)));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task PuedeAprobar_DependeDeSiEsResponsableDelRecurso(bool esResponsable)
    {
        _recursoAprobadorDa.Setup(d => d.Existe(IdRecurso, IdAprobador)).ReturnsAsync(esResponsable);

        Assert.Equal(esResponsable, await _validador.PuedeAprobar(IdAprobador, IdRecurso));
    }
}
