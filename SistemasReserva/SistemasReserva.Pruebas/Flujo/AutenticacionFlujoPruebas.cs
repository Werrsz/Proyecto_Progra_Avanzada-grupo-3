using Abstracciones.DTOs.Autenticacion;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IUsuarioDA;
using Abstracciones.Interfaces.Servicios;
using Abstracciones.Modelos;
using Flujo.Implementaciones.AutenticacionFlujo;
using Moq;

namespace SistemasReserva.Pruebas.Flujo;

public class AutenticacionFlujoPruebas
{
    private const string Correo = "admin@reservas.test";
    private const string Contrasena = "Reservas#2026";

    private readonly Mock<IUsuarioDa> _usuarioDa = new();
    private readonly Mock<IHasherContrasena> _hasher = new();
    private readonly Mock<IGeneradorToken> _generador = new();
    private readonly AutenticacionFlujo _flujo;

    public AutenticacionFlujoPruebas()
    {
        _hasher.Setup(h => h.Verificar("hash", Contrasena)).Returns(true);
        _generador.Setup(g => g.Generar(It.IsAny<Usuario>()))
            .Returns(new TokenGenerado("token-jwt", new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc)));
        _flujo = new AutenticacionFlujo(_usuarioDa.Object, _hasher.Object, _generador.Object);
    }

    private void ConUsuario(bool activo = true) =>
        _usuarioDa.Setup(d => d.ObtenerPorCorreo(Correo)).ReturnsAsync(new Usuario
        {
            IdUsuario = 1,
            Nombre = "Admin",
            Correo = Correo,
            PasswordHash = "hash",
            Activo = activo,
            Rol = new Rol { Nombre = "Administrador" }
        });

    [Fact]
    public async Task IniciarSesion_CredencialesCorrectas_DevuelveTokenYRol()
    {
        ConUsuario();

        // El correo se normaliza: mayúsculas y espacios no impiden iniciar sesión.
        var sesion = await _flujo.IniciarSesion(new LoginDto { Correo = " ADMIN@reservas.test ", Contrasena = Contrasena });

        Assert.Equal("token-jwt", sesion.Token);
        Assert.Equal("Administrador", sesion.Rol);
    }

    [Fact]
    public async Task IniciarSesion_ContrasenaIncorrecta_LanzaCredencialesInvalidas()
    {
        ConUsuario();

        await Assert.ThrowsAsync<CredencialesInvalidasException>(() =>
            _flujo.IniciarSesion(new LoginDto { Correo = Correo, Contrasena = "otra" }));
        _generador.Verify(g => g.Generar(It.IsAny<Usuario>()), Times.Never);
    }

    [Fact]
    public async Task IniciarSesion_CorreoInexistente_LanzaCredencialesInvalidas()
    {
        await Assert.ThrowsAsync<CredencialesInvalidasException>(() =>
            _flujo.IniciarSesion(new LoginDto { Correo = "nadie@reservas.test", Contrasena = Contrasena }));
    }

    [Fact]
    public async Task IniciarSesion_UsuarioDesactivado_LanzaAccesoDenegado()
    {
        ConUsuario(activo: false);

        await Assert.ThrowsAsync<AccesoDenegadoException>(() =>
            _flujo.IniciarSesion(new LoginDto { Correo = Correo, Contrasena = Contrasena }));
    }
}
