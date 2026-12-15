using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Abstracciones.DTOs.Autenticacion;
using Abstracciones.DTOs.Reserva;
using Abstracciones.DTOs.RegistroUso;
using Abstracciones.Enums;
using Abstracciones.Modelos;

namespace SistemasReserva.Pruebas.Integracion;

/// <summary>
/// Pruebas de integración con WebApplicationFactory&lt;Program&gt;: autenticación (JWT), autorización por rol, reglas de negocio
/// de Recepción y errores en formato ProblemDetails. Usan el reloj real, por eso las horas se calculan relativas a "ahora"
/// con márgenes amplios.
/// </summary>
public class RecepcionIntegracionPruebas(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private static DateTime Ahora => TimeProvider.System.GetLocalNow().DateTime;

    private async Task<HttpClient> ClienteComo(string correo)
    {
        var cliente = fabrica.CreateClient();
        var respuesta = await cliente.PostAsJsonAsync("/api/autenticacion/login",
            new LoginDto { Correo = correo, Contrasena = DatosEnMemoria.Contrasena });
        respuesta.EnsureSuccessStatusCode();

        var sesion = (await respuesta.Content.ReadFromJsonAsync<SesionDto>(Json))!;
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", sesion.Token);
        return cliente;
    }

    private Task<HttpClient> ComoRecepcion() => ClienteComo("recepcion@reservas.test");

    private static async Task<JsonElement> LeerProblema(HttpResponseMessage respuesta)
    {
        // Todo error del API debe salir como application/problem+json.
        Assert.Equal("application/problem+json", respuesta.Content.Headers.ContentType?.MediaType);
        using var documento = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        return documento.RootElement.Clone();
    }

    // ---------------- Autenticación ----------------

    [Fact]
    public async Task Login_ConCredencialesCorrectas_Devuelve200ConTokenYRol()
    {
        var cliente = fabrica.CreateClient();

        var respuesta = await cliente.PostAsJsonAsync("/api/autenticacion/login",
            new LoginDto { Correo = "recepcion@reservas.test", Contrasena = DatosEnMemoria.Contrasena });

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var sesion = (await respuesta.Content.ReadFromJsonAsync<SesionDto>(Json))!;
        Assert.False(string.IsNullOrWhiteSpace(sesion.Token));
        Assert.Equal(Abstracciones.Constantes.Roles.Recepcion, sesion.Rol);
    }

    [Fact]
    public async Task Login_ConContrasenaIncorrecta_Devuelve401EnFormatoProblemDetails()
    {
        var cliente = fabrica.CreateClient();

        var respuesta = await cliente.PostAsJsonAsync("/api/autenticacion/login",
            new LoginDto { Correo = "recepcion@reservas.test", Contrasena = "incorrecta" });

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        var problema = await LeerProblema(respuesta);
        Assert.Equal(401, problema.GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task Entrega_SinToken_Devuelve401()
    {
        var cliente = fabrica.CreateClient();
        var reserva = fabrica.Datos.NuevaReserva(EstadoReserva.Aprobada, Ahora.AddMinutes(-5));

        var respuesta = await cliente.PostAsync($"/api/recepcion/reservas/{reserva.IdReserva}/entrega", null);

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        Assert.Equal(EstadoReserva.Aprobada, reserva.Estado);
    }

    // ---------------- Autorización por rol ----------------

    [Theory]
    [InlineData("usuario@reservas.test")]
    [InlineData("aprobador@reservas.test")]
    [InlineData("admin@reservas.test")]
    public async Task Entrega_ConUnRolQueNoEsRecepcion_Devuelve403YNoCambiaLaReserva(string correo)
    {
        var cliente = await ClienteComo(correo);
        var reserva = fabrica.Datos.NuevaReserva(EstadoReserva.Aprobada, Ahora.AddMinutes(-5));

        var respuesta = await cliente.PostAsync($"/api/recepcion/reservas/{reserva.IdReserva}/entrega", null);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
        Assert.Equal(EstadoReserva.Aprobada, reserva.Estado);
    }

    // ---------------- Entrega: regla de negocio HU-11 ----------------

    [Fact]
    public async Task Entrega_DentroDeLosPrimeros15Minutos_Devuelve201YLaReservaQuedaEnUsoConBitacora()
    {
        var cliente = await ComoRecepcion();
        var reserva = fabrica.Datos.NuevaReserva(EstadoReserva.Aprobada, Ahora.AddMinutes(-5));

        var respuesta = await cliente.PostAsync($"/api/recepcion/reservas/{reserva.IdReserva}/entrega", null);

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        Assert.NotNull(respuesta.Headers.Location);
        var registro = (await respuesta.Content.ReadFromJsonAsync<RegistroUsoRespuestaDto>(Json))!;
        Assert.Equal(reserva.IdReserva, registro.IdReserva);
        Assert.Equal(4, registro.IdUsuarioRecepcion);
        Assert.Null(registro.Devolucion);

        Assert.Equal(EstadoReserva.EnUso, reserva.Estado);
        var anotacion = Assert.Single(fabrica.Datos.Bitacora, b => b.IdReserva == reserva.IdReserva);
        Assert.Equal(4, anotacion.IdUsuario);
        Assert.Equal(EstadoReserva.EnUso, anotacion.EstadoNuevo);
    }

    [Fact]
    public async Task Entrega_PasadosLos15Minutos_Devuelve400ProblemDetailsConLaReglaHU11()
    {
        var cliente = await ComoRecepcion();
        var reserva = fabrica.Datos.NuevaReserva(EstadoReserva.Aprobada, Ahora.AddMinutes(-40));

        var respuesta = await cliente.PostAsync($"/api/recepcion/reservas/{reserva.IdReserva}/entrega", null);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var problema = await LeerProblema(respuesta);
        Assert.Equal(400, problema.GetProperty("status").GetInt32());
        Assert.Equal("HU-11", problema.GetProperty("regla").GetString());
        Assert.Equal(EstadoReserva.Aprobada, reserva.Estado);
        Assert.DoesNotContain(fabrica.Datos.Bitacora, b => b.IdReserva == reserva.IdReserva);
    }

    [Fact]
    public async Task Entrega_ReservaInexistente_Devuelve404ProblemDetails()
    {
        var cliente = await ComoRecepcion();

        var respuesta = await cliente.PostAsync("/api/recepcion/reservas/999999/entrega", null);

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        Assert.Equal(404, (await LeerProblema(respuesta)).GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task Entrega_CuandoOtroUsuarioModificoLaReserva_Devuelve409ProblemDetails()
    {
        var cliente = await ComoRecepcion();
        var reserva = fabrica.Datos.NuevaReserva(EstadoReserva.Aprobada, Ahora.AddMinutes(-5));

        fabrica.Datos.SimularConflicto = true;
        try
        {
            var respuesta = await cliente.PostAsync($"/api/recepcion/reservas/{reserva.IdReserva}/entrega", null);

            Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
            Assert.Equal(409, (await LeerProblema(respuesta)).GetProperty("status").GetInt32());
        }
        finally
        {
            fabrica.Datos.SimularConflicto = false;
        }

        Assert.DoesNotContain(fabrica.Datos.Registros, r => r.IdReserva == reserva.IdReserva);
    }

    // ---------------- Devolución: regla de negocio HU-12 / RN-07 ----------------

    [Fact]
    public async Task Devolucion_DanadaSinObservacion_Devuelve400ConLaReglaHU12YLaReservaSigueEnUso()
    {
        var cliente = await ComoRecepcion();
        var reserva = ReservaEntregada();

        var respuesta = await cliente.PostAsJsonAsync($"/api/recepcion/reservas/{reserva.IdReserva}/devolucion",
            new { estado = "Danado" });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Equal("HU-12", (await LeerProblema(respuesta)).GetProperty("regla").GetString());
        Assert.Equal(EstadoReserva.EnUso, reserva.Estado);
    }

    [Fact]
    public async Task Devolucion_DanadaConObservacion_Devuelve200CompletaLaReservaYQuedaParaRevision()
    {
        var cliente = await ComoRecepcion();
        var reserva = ReservaEntregada();

        var respuesta = await cliente.PostAsJsonAsync($"/api/recepcion/reservas/{reserva.IdReserva}/devolucion",
            new { estado = "Danado", observacion = "Pantalla rota" });

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var registro = (await respuesta.Content.ReadFromJsonAsync<RegistroUsoRespuestaDto>(Json))!;
        Assert.Equal(EstadoDevolucion.Danado, registro.EstadoDevolucion);
        Assert.True(registro.RequiereRevision);
        Assert.NotNull(registro.Devolucion);
        Assert.Equal(EstadoReserva.Completada, reserva.Estado);
    }

    [Fact]
    public async Task Entregas_ListaSoloLasReservasAprobadas()
    {
        var cliente = await ComoRecepcion();
        var aprobada = fabrica.Datos.NuevaReserva(EstadoReserva.Aprobada, Ahora.AddDays(30));
        var cancelada = fabrica.Datos.NuevaReserva(EstadoReserva.Cancelada, Ahora.AddDays(30));

        var respuesta = await cliente.GetAsync("/api/recepcion/entregas?tamano=50");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var pagina = (await respuesta.Content.ReadFromJsonAsync<PaginaDto<ReservaRespuestaDto>>(Json))!;
        Assert.All(pagina.Elementos, r => Assert.Equal(EstadoReserva.Aprobada, r.Estado));
        Assert.Contains(pagina.Elementos, r => r.IdReserva == aprobada.IdReserva);
        Assert.DoesNotContain(pagina.Elementos, r => r.IdReserva == cancelada.IdReserva);
    }

    // ---------------- Historial (HU-16) ----------------

    [Fact]
    public async Task Historial_ComoAdministrador_Devuelve200ConLaBitacoraEnOrdenCronologico()
    {
        var admin = await ClienteComo("admin@reservas.test");
        var recepcion = await ComoRecepcion();
        var reserva = fabrica.Datos.NuevaReserva(EstadoReserva.Aprobada, Ahora.AddMinutes(-5));
        await recepcion.PostAsync($"/api/recepcion/reservas/{reserva.IdReserva}/entrega", null);
        await recepcion.PostAsJsonAsync($"/api/recepcion/reservas/{reserva.IdReserva}/devolucion", new { estado = "Conforme" });

        var respuesta = await admin.GetAsync($"/api/reserva/{reserva.IdReserva}/historial");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var historial = (await respuesta.Content.ReadFromJsonAsync<HistorialReservaDto>(Json))!;
        Assert.Equal(
            new[] { EstadoReserva.EnUso, EstadoReserva.Completada },
            historial.Bitacora.Select(b => b.EstadoNuevo).ToArray());
        Assert.All(historial.Bitacora, b => Assert.Equal("Recepción de Prueba", b.Usuario));
    }

    [Fact]
    public async Task Historial_ComoUsuarioNormal_Devuelve403()
    {
        var cliente = await ClienteComo("usuario@reservas.test");
        var reserva = fabrica.Datos.NuevaReserva(EstadoReserva.Aprobada, Ahora.AddDays(1));

        var respuesta = await cliente.GetAsync($"/api/reserva/{reserva.IdReserva}/historial");

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    // ---------------- RN-09: desactivar un recurso con reservas futuras ----------------

    [Fact]
    public async Task DesactivarRecurso_ConReservasFuturasSinConfirmar_Devuelve409PidiendoConfirmacion()
    {
        var admin = await ClienteComo("admin@reservas.test");
        var recurso = NuevoRecursoConReservasFuturas(idRecurso: 501, reservas: 2);

        var respuesta = await admin.PutAsJsonAsync($"/api/recurso/{recurso.IdRecurso}", CuerpoDeActualizacion(recurso, confirmar: false));

        Assert.Equal(HttpStatusCode.Conflict, respuesta.StatusCode);
        var problema = await LeerProblema(respuesta);
        Assert.True(problema.GetProperty("requiereConfirmacion").GetBoolean());
        Assert.Equal(2, problema.GetProperty("reservasAfectadas").GetInt32());
        Assert.True(recurso.Activo); // no se desactivó
    }

    [Fact]
    public async Task DesactivarRecurso_ConfirmandoLaDesactivacion_Devuelve200YElRecursoQuedaInactivo()
    {
        var admin = await ClienteComo("admin@reservas.test");
        var recurso = NuevoRecursoConReservasFuturas(idRecurso: 502, reservas: 2);

        var respuesta = await admin.PutAsJsonAsync($"/api/recurso/{recurso.IdRecurso}", CuerpoDeActualizacion(recurso, confirmar: true));

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.False(recurso.Activo);
    }

    [Fact]
    public async Task DesactivarRecurso_SinReservasFuturas_NoPideConfirmacion()
    {
        var admin = await ClienteComo("admin@reservas.test");
        var recurso = NuevoRecursoConReservasFuturas(idRecurso: 503, reservas: 0);

        var respuesta = await admin.PutAsJsonAsync($"/api/recurso/{recurso.IdRecurso}", CuerpoDeActualizacion(recurso, confirmar: false));

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.False(recurso.Activo);
    }

    // ---------------- Auxiliares ----------------

    /// <summary>Reserva ya entregada: EnUso y con su registro de entrega.</summary>
    private Reserva ReservaEntregada()
    {
        var reserva = fabrica.Datos.NuevaReserva(EstadoReserva.EnUso, Ahora.AddMinutes(-30));
        fabrica.Datos.Registros.Add(new RegistroDeUso
        {
            IdRegistro = 5000 + reserva.IdReserva,
            IdReserva = reserva.IdReserva,
            IdUsuarioRecepcion = 4,
            Entrega = DateTime.UtcNow.AddMinutes(-25),
            UsuarioRecepcion = fabrica.Datos.Usuarios.First(u => u.IdUsuario == 4)
        });
        return reserva;
    }

    private Recurso NuevoRecursoConReservasFuturas(int idRecurso, int reservas)
    {
        var recurso = new Recurso
        {
            IdRecurso = idRecurso, Codigo = $"SALA-{idRecurso}", Nombre = $"Sala {idRecurso}",
            Tipo = TipoRecurso.Sala, Capacidad = 10, RequiereAprobacion = false, Activo = true
        };
        fabrica.Datos.Recursos.Add(recurso);
        fabrica.Datos.ReservasFuturasPorRecurso[idRecurso] = reservas;
        return recurso;
    }

    private static object CuerpoDeActualizacion(Recurso r, bool confirmar) => new
    {
        codigo = r.Codigo, nombre = r.Nombre, tipo = "Sala", capacidad = r.Capacidad,
        requiereAprobacion = false, activo = false, confirmarDesactivacion = confirmar
    };
}
