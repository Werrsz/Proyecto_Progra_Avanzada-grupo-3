using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SistemasReserva.Web.Filtros;
using SistemasReserva.Web.Opciones;
using SistemasReserva.Web.Seguridad;
using SistemasReserva.Web.Servicios;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(o =>
{
    // Token anti-falsificación obligatorio en todos los POST.
    o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    o.Filters.Add<FiltroSesionExpirada>();
});

// Razor no convierte tildes y eñes en entidades HTML (el HTML generado queda legible).
builder.Services.Configure<Microsoft.Extensions.WebEncoders.WebEncoderOptions>(o =>
    o.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

// URL del API (patrón Options).
builder.Services.AddOptions<ApiOpciones>()
    .Bind(builder.Configuration.GetSection(ApiOpciones.Seccion))
    .ValidateDataAnnotations()
    .ValidateOnStart();

// Autenticación con cookie HttpOnly. El JWT del API viaja dentro de la cookie (cifrada), nunca en localStorage.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(o =>
    {
        o.LoginPath = "/Cuenta/Login";
        o.LogoutPath = "/Cuenta/Logout";
        o.AccessDeniedPath = "/Cuenta/AccesoDenegado";
        o.Cookie.Name = "SistemasReserva.Sesion";
        o.Cookie.HttpOnly = true;
        o.Cookie.SameSite = SameSiteMode.Strict;
        // En desarrollo se permite http (perfil "http"); fuera de desarrollo la cookie solo viaja por HTTPS.
        o.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        o.SlidingExpiration = false;
    });
builder.Services.AddAuthorization();

// Singleton: el menú no guarda estado, solo depende del usuario que recibe como parámetro.
builder.Services.AddSingleton<IServicioMenu, ServicioMenu>();

// Clientes tipados con IHttpClientFactory. TokenJwtHandler es Transient porque los DelegatingHandler
// los crea y recicla la fábrica; IHttpContextAccessor le da acceso a la cookie de la petición actual.
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<TokenJwtHandler>();

void ConfigurarCliente(IServiceProvider sp, HttpClient cliente) =>
    cliente.BaseAddress = new Uri(sp.GetRequiredService<IOptions<ApiOpciones>>().Value.UrlBase);

builder.Services.AddHttpClient<IApiAutenticacionCliente, ApiAutenticacionCliente>(ConfigurarCliente);
builder.Services.AddHttpClient<IApiRecursosCliente, ApiRecursosCliente>(ConfigurarCliente)
    .AddHttpMessageHandler<TokenJwtHandler>();

builder.Services.AddHttpClient<IApiReservasCliente, ApiReservasCliente>(ConfigurarCliente)
    .AddHttpMessageHandler<TokenJwtHandler>();    

builder.Services.AddHttpClient<IApiRecepcionCliente, ApiRecepcionCliente>(ConfigurarCliente)
    .AddHttpMessageHandler<TokenJwtHandler>();

builder.Services.AddHttpClient<IApiHistorialCliente, ApiHistorialCliente>(ConfigurarCliente)
    .AddHttpMessageHandler<TokenJwtHandler>();

builder.Services.AddHttpClient<IApiSancionesCliente, ApiSancionesCliente>(ConfigurarCliente)
    .AddHttpMessageHandler<TokenJwtHandler>();

builder.Services.AddHttpClient<IApiReportesCliente, ApiReportesCliente>(ConfigurarCliente)
    .AddHttpMessageHandler<TokenJwtHandler>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

var cultura = new CultureInfo("es-CR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(cultura),
    SupportedCultures = [cultura],
    SupportedUICultures = [cultura]
});

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
