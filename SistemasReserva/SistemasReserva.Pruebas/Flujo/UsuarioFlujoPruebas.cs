using Abstracciones.DTOs.Usuario;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IRolDA;
using Abstracciones.Interfaces.DA.IUsuarioDA;
using Abstracciones.Interfaces.Servicios;
using Abstracciones.Modelos;
using Flujo.Implementaciones.UsuarioFlujo;
using Moq;

namespace SistemasReserva.Pruebas.Flujo;

public class UsuarioFlujoPruebas
{
    private readonly Mock<IUsuarioDa> _usuarioDa = new();
    private readonly Mock<IRolDa> _rolDa = new();
    private readonly Mock<IHasherContrasena> _hasher = new();
    private readonly UsuarioFlujo _flujo;

    public UsuarioFlujoPruebas()
    {
        _rolDa.Setup(d => d.ObtenerRol(3)).ReturnsAsync(new Rol { IdRol = 3, Nombre = "Usuario" });
        _hasher.Setup(h => h.Hashear(It.IsAny<string>())).Returns("hash-seguro");
        _usuarioDa.Setup(d => d.CrearUsuario(It.IsAny<Usuario>()))
            .ReturnsAsync((Usuario u) => { u.IdUsuario = 7; return u; });
        _usuarioDa.Setup(d => d.ObtenerUsuario(7))
            .ReturnsAsync(new Usuario { IdUsuario = 7, Nombre = "Ana", Correo = "ana@reservas.test", IdRol = 3, Rol = new Rol { Nombre = "Usuario" } });
        _flujo = new UsuarioFlujo(_usuarioDa.Object, _rolDa.Object, _hasher.Object);
    }

    private static UsuarioCrearDto NuevoUsuario(int idRol = 3) => new()
    {
        Nombre = "Ana",
        Identificacion = "123456789",
        Correo = "Ana@Reservas.test",
        Contrasena = "Secreta#123",
        IdRol = idRol
    };

    [Fact]
    public async Task CrearUsuario_DatosValidos_GuardaElHashNoLaContrasena()
    {
        var respuesta = await _flujo.CrearUsuario(NuevoUsuario());

        _usuarioDa.Verify(d => d.CrearUsuario(It.Is<Usuario>(u =>
            u.PasswordHash == "hash-seguro" && u.Correo == "ana@reservas.test")), Times.Once);
        Assert.Equal("Usuario", respuesta.Rol);
    }

    [Fact]
    public async Task CrearUsuario_CorreoDuplicado_LanzaConflictoYNoGuarda()
    {
        _usuarioDa.Setup(d => d.ExisteCorreo("ana@reservas.test", null)).ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictoException>(() => _flujo.CrearUsuario(NuevoUsuario()));
        _usuarioDa.Verify(d => d.CrearUsuario(It.IsAny<Usuario>()), Times.Never);
    }

    [Fact]
    public async Task CrearUsuario_RolInexistente_LanzaNoEncontrado()
    {
        await Assert.ThrowsAsync<NoEncontradoException>(() => _flujo.CrearUsuario(NuevoUsuario(idRol: 99)));
    }
}
