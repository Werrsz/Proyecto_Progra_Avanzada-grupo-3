using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Abstracciones.DTOs.Autenticacion;
using Abstracciones.DTOs.Reserva;
using Abstracciones.Enums;
using Abstracciones.Modelos;

namespace SistemasReserva.Pruebas.Integracion;

/// <summary>
/// Sanciones (RN-06), ETag con 304, cabeceras de paginación y reportes CSV (HU-17) a través del API real en memoria:
/// autenticación JWT, autorización por rol, ProblemDetails y reglas de Flujo.
/// </summary>
public class SancionesReportesIntegracionPruebas(FabricaApi fabrica) : IClassFixture<FabricaApi>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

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

    private Sancion AgregarSancion(int idSancionado, bool activa = true)
    {
        var ahora = DateTime.UtcNow;
        var sancion = new Sancion
        {
            IdSancionado = idSancionado, Tipo = TipoSancion.Automatica, Motivo = "3 ausencias en 30 días",
            FechaInicio = ahora.AddDays(-1), FechaFin = ahora.AddDays(6), Activo = activa
        };
        lock (fabrica.Datos.Sanciones)
        {
            sancion.IdSancion = fabrica.Datos.Sanciones.Count + 1;
            fabrica.Datos.Sanciones.Add(sancion);
        }
        return sancion;
    }

    // ---------------- RN-06: bloqueo al reservar (403) ----------------

    [Fact]
    public async Task CrearReserva_UsuarioConSancionActiva_Devuelve403ConMotivo()
    {
        AgregarSancion(idSancionado: 3);
        var cliente = await ClienteComo("usuario@reservas.test");

        var respuesta = await cliente.PostAsJsonAsync("/api/reserva", new ReservaCrearDto
        {
            IdRecurso = 1, Inicio = DateTime.Now.AddDays(3), Fin = DateTime.Now.AddDays(3).AddHours(1), Asistentes = 2
        });

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
        Assert.Equal("application/problem+json", respuesta.Content.Headers.ContentType?.MediaType);
        Assert.Contains("3 ausencias en 30 días", await respuesta.Content.ReadAsStringAsync());
    }

    // ---------------- Autorización ----------------

    [Theory]
    [InlineData("usuario@reservas.test")]
    [InlineData("recepcion@reservas.test")]
    public async Task Sanciones_RolDistintoDeAdministrador_Devuelve403(string correo)
    {
        var cliente = await ClienteComo(correo);

        Assert.Equal(HttpStatusCode.Forbidden, (await cliente.GetAsync("/api/sancion")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await cliente.GetAsync("/api/reporte/ocupacion")).StatusCode);
    }

    [Fact]
    public async Task Sanciones_SinToken_Devuelve401()
    {
        var respuesta = await fabrica.CreateClient().GetAsync("/api/sancion");

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
    }

    // ---------------- HTTP avanzado: ETag, 304 y paginación ----------------

    [Fact]
    public async Task ListarSanciones_DevuelveEtagYCabecerasDePaginacion()
    {
        AgregarSancion(3);
        var cliente = await ClienteComo("admin@reservas.test");

        var respuesta = await cliente.GetAsync("/api/sancion?pagina=1&tamano=1");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.NotNull(respuesta.Headers.ETag);
        Assert.True(int.Parse(respuesta.Headers.GetValues("X-Total-Count").Single()) >= 1);
        Assert.Equal("1", respuesta.Headers.GetValues("X-Page").Single());
        Assert.Equal("1", respuesta.Headers.GetValues("X-Page-Size").Single());
        Assert.True(respuesta.Headers.Contains("X-Total-Pages"));
    }

    [Fact]
    public async Task ListarSanciones_ConIfNoneMatchIgual_Devuelve304SinCuerpo()
    {
        AgregarSancion(3);
        var cliente = await ClienteComo("admin@reservas.test");
        var primera = await cliente.GetAsync("/api/sancion");

        var peticion = new HttpRequestMessage(HttpMethod.Get, "/api/sancion");
        peticion.Headers.IfNoneMatch.Add(primera.Headers.ETag!);
        var segunda = await cliente.SendAsync(peticion);

        Assert.Equal(HttpStatusCode.NotModified, segunda.StatusCode);
        Assert.Equal(primera.Headers.ETag, segunda.Headers.ETag);
        Assert.Empty(await segunda.Content.ReadAsStringAsync());
        Assert.True(segunda.Headers.Contains("X-Total-Count")); // las cabeceras de paginación también viajan en el 304
    }

    [Fact]
    public async Task ListarSanciones_ConIfNoneMatchViejo_Devuelve200ConEtagNuevo()
    {
        var cliente = await ClienteComo("admin@reservas.test");
        var primera = await cliente.GetAsync("/api/sancion");

        AgregarSancion(3); // el contenido cambia

        var peticion = new HttpRequestMessage(HttpMethod.Get, "/api/sancion");
        peticion.Headers.IfNoneMatch.Add(primera.Headers.ETag!);
        var segunda = await cliente.SendAsync(peticion);

        Assert.Equal(HttpStatusCode.OK, segunda.StatusCode);
        Assert.NotEqual(primera.Headers.ETag, segunda.Headers.ETag);
    }

    // ---------------- Levantar ----------------

    [Fact]
    public async Task LevantarSancion_RegistraQuienYCuandoYLaSegundaVezDaConflicto()
    {
        var sancion = AgregarSancion(3);
        var cliente = await ClienteComo("admin@reservas.test");

        var primera = await cliente.PostAsync($"/api/sancion/{sancion.IdSancion}/levantar", null);
        var segunda = await cliente.PostAsync($"/api/sancion/{sancion.IdSancion}/levantar", null);

        Assert.Equal(HttpStatusCode.OK, primera.StatusCode);
        Assert.Equal(1, sancion.IdUsuarioLevanto);
        Assert.NotNull(sancion.FechaLevantada);
        Assert.False(sancion.Activo);
        Assert.Equal(HttpStatusCode.Conflict, segunda.StatusCode);
    }

    // ---------------- Reportes CSV ----------------

    [Fact]
    public async Task ReporteOcupacion_DevuelveCsvUtf8ConBomYNombreDeArchivo()
    {
        var cliente = await ClienteComo("admin@reservas.test");

        var respuesta = await cliente.GetAsync("/api/reporte/ocupacion");
        var bytes = await respuesta.Content.ReadAsByteArrayAsync();

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal("text/csv", respuesta.Content.Headers.ContentType?.MediaType);
        Assert.StartsWith("reporte-ocupacion-", respuesta.Content.Headers.ContentDisposition?.FileName);
        Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, bytes[..3]);
        Assert.Contains("Código;Recurso;Tipo", System.Text.Encoding.UTF8.GetString(bytes));
        Assert.Contains("SALA-101;Sala de estudio 101;Sala;2;1;1;3", System.Text.Encoding.UTF8.GetString(bytes));
    }

    [Fact]
    public async Task ReporteSinDatos_TraeSoloEncabezados()
    {
        var cliente = await ClienteComo("admin@reservas.test");

        var bytes = await cliente.GetByteArrayAsync("/api/reporte/reservas-por-usuario");

        var lineas = System.Text.Encoding.UTF8.GetString(bytes).TrimEnd('\r', '\n').Split("\r\n");
        Assert.Single(lineas);
    }

    [Fact]
    public async Task Reporte_ConRangoInvertido_Devuelve400ProblemDetails()
    {
        var cliente = await ClienteComo("admin@reservas.test");

        var respuesta = await cliente.GetAsync("/api/reporte/ocupacion?desde=2026-12-20&hasta=2026-12-01");

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        Assert.Equal("application/problem+json", respuesta.Content.Headers.ContentType?.MediaType);
    }
}
