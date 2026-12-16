using Abstracciones.Interfaces.DA.IAprobacionDA;
using Abstracciones.Interfaces.DA.IBitacoraReservaDA;
using Abstracciones.Interfaces.DA.IBloqueoDA;
using Abstracciones.Interfaces.DA.ICaracteristicaDA;
using Abstracciones.Interfaces.DA.IHorarioRecursoDA;
using Abstracciones.Interfaces.DA.IRecursoAprobadorDA;
using Abstracciones.Interfaces.DA.IRecursoCaracteristicaDA;
using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Interfaces.DA.IRegistroUsoDA;
using Abstracciones.Interfaces.DA.IReservaSeguimientoDA;
using Abstracciones.Interfaces.DA.IReservaConsultaDA;
using Abstracciones.Interfaces.DA.IReservaDA;
using Abstracciones.Interfaces.DA.IRolDA;
using Abstracciones.Interfaces.DA.ITransaccionDA;
using Abstracciones.Interfaces.DA.IUsuarioDA;
using Abstracciones.Interfaces.Flujo.IAprobacionFlujo;
using Abstracciones.Interfaces.Flujo.IAutenticacionFlujo;
using Abstracciones.Interfaces.Flujo.IBloqueoFlujo;
using Abstracciones.Interfaces.Flujo.IHistorialReservaFlujo;
using Abstracciones.Interfaces.Flujo.IRegistroUsoFlujo;
using Abstracciones.Interfaces.Flujo.ITareaReservasFlujo;
using Abstracciones.Interfaces.Flujo.ICaracteristicaFlujo;
using Abstracciones.Interfaces.Flujo.IHorarioRecursoFlujo;
using Abstracciones.Interfaces.Flujo.IRecursoAprobadorFlujo;
using Abstracciones.Interfaces.Flujo.IRecursoCaracteristicaFlujo;
using Abstracciones.Interfaces.Flujo.IRecursoFlujo;
using Abstracciones.Interfaces.Flujo.IReservaConsultaFlujo;
using Abstracciones.Interfaces.Flujo.IReservaFlujo;
using Abstracciones.Interfaces.Flujo.IRolFlujo;
using Abstracciones.Interfaces.Flujo.IUsuarioFlujo;
using Abstracciones.Interfaces.Flujo.IValidadores;
using Abstracciones.Interfaces.Servicios;
using Abstracciones.Opciones;
using DA.Contexto;
using DA.Implementaciones.AprobacionDa;
using DA.Implementaciones.BitacoraReservaDa;
using DA.Implementaciones.BloqueoDa;
using DA.Implementaciones.CaracteristicaDa;
using DA.Implementaciones.HorarioRecursoDa;
using DA.Implementaciones.RecursoAprobadorDa;
using DA.Implementaciones.RecursoCaracteristicaDa;
using DA.Implementaciones.RecursoDa;
using DA.Implementaciones.RegistroUsoDa;
using DA.Implementaciones.ReservaSeguimientoDa;
using DA.Implementaciones.ReservaConsultaDa;
using DA.Implementaciones.ReservaDa;
using DA.Implementaciones.RolDa;
using DA.Implementaciones.TransaccionDa;
using DA.Implementaciones.UsuarioDa;
using Flujo.Implementaciones.AprobacionFlujo;
using Flujo.Implementaciones.AutenticacionFlujo;
using Flujo.Implementaciones.BloqueoFlujo;
using Flujo.Implementaciones.HistorialReservaFlujo;
using Flujo.Implementaciones.RegistroUsoFlujo;
using Flujo.Implementaciones.TareaReservasFlujo;
using Flujo.Implementaciones.CaracteristicaFlujo;
using Flujo.Implementaciones.HorarioRecursoFlujo;
using Flujo.Implementaciones.RecursoAprobadorFlujo;
using Flujo.Implementaciones.RecursoCaracteristicaFlujo;
using Flujo.Implementaciones.RecursoFlujo;
using Flujo.Implementaciones.ReservaConsultaFlujo;
using Flujo.Implementaciones.ReservaFlujo;
using Flujo.Implementaciones.RolFlujo;
using Flujo.Implementaciones.UsuarioFlujo;
using Flujo.Implementaciones.Validadores;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using SistemasReserva.API.Documentacion;
using SistemasReserva.API.Manejadores;
using SistemasReserva.API.Seguridad;
using SistemasReserva.API.TareasSegundoPlano;
using System.Text;
using System.Text.Json.Serialization;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Errores: todas las respuestas de error usan ProblemDetails (application/problem+json).
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ManejadorExcepcionesGlobal>();

// Base de datos. La cadena de conexión viene de user-secrets (desarrollo) o variables de entorno.
builder.Services.AddDbContext<ContextoDb>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Opciones del JWT (patrón Options). ValidateOnStart hace fallar el arranque si falta la Clave.
builder.Services.AddOptions<JwtOpciones>()
    .Bind(builder.Configuration.GetSection(JwtOpciones.Seccion))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<ReservasOpciones>()
    .Bind(builder.Configuration.GetSection(ReservasOpciones.Seccion))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddSingleton(sp => sp.GetRequiredService<IOptions<ReservasOpciones>>().Value);

// Recepción y tarea automática (RN-05, RN-08, HU-11): tolerancia de entrega e intervalo de la tarea, desde la configuración.
builder.Services.AddOptions<RecepcionOpciones>()
    .Bind(builder.Configuration.GetSection(RecepcionOpciones.Seccion))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddSingleton(sp => sp.GetRequiredService<IOptions<RecepcionOpciones>>().Value);

builder.Services.AddOptions<TareaReservasOpciones>()
    .Bind(builder.Configuration.GetSection(TareaReservasOpciones.Seccion))
    .ValidateDataAnnotations()
    .ValidateOnStart();


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtOpciones>>((jwt, opciones) =>
    {
        var o = opciones.Value;
        jwt.MapInboundClaims = false; // conserva los nombres cortos de los claims ("role", "name"...)
        jwt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = o.Emisor,
            ValidateAudience = true,
            ValidAudience = o.Audiencia,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(o.Clave)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = ClaimsJwt.Nombre,
            RoleClaimType = ClaimsJwt.Rol
        };
    });
builder.Services.AddAuthorization();

// ---------------- Inyección de dependencias ----------------
// Singleton: servicios sin estado, seguros para compartir entre peticiones.
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IHasherContrasena, HasherContrasena>();
builder.Services.AddSingleton<IGeneradorToken, GeneradorTokenJwt>();

// Scoped (una instancia por petición): DA depende del DbContext, que es Scoped y no es seguro entre hilos;
// Flujo depende de DA, así que tampoco puede vivir más que la petición.
builder.Services.AddScoped<IUsuarioDa, UsuarioDa>();
builder.Services.AddScoped<IRolDa, RolDa>();
builder.Services.AddScoped<IRecursoDa, RecursoDa>();
builder.Services.AddScoped<ICaracteristicaDa, CaracteristicaDa>();
builder.Services.AddScoped<IRecursoCaracteristicaDa, RecursoCaracteristicaDa>();
builder.Services.AddScoped<IHorarioRecursoDa, HorarioRecursoDa>();
builder.Services.AddScoped<IBloqueoDa, BloqueoDa>();
builder.Services.AddScoped<IRecursoAprobadorDa, RecursoAprobadorDa>();

builder.Services.AddScoped<IAutenticacionFlujo, AutenticacionFlujo>();
builder.Services.AddScoped<IUsuarioFlujo, UsuarioFlujo>();
builder.Services.AddScoped<IRolFlujo, RolFlujo>();
builder.Services.AddScoped<IRecursoFlujo, RecursoFlujo>();
builder.Services.AddScoped<ICaracteristicaFlujo, CaracteristicaFlujo>();
builder.Services.AddScoped<IRecursoCaracteristicaFlujo, RecursoCaracteristicaFlujo>();
builder.Services.AddScoped<IHorarioRecursoFlujo, HorarioRecursoFlujo>();
builder.Services.AddScoped<IBloqueoFlujo, BloqueoFlujo>();
builder.Services.AddScoped<IRecursoAprobadorFlujo, RecursoAprobadorFlujo>();
builder.Services.AddScoped<IValidadorDisponibilidadRecurso, ValidadorDisponibilidadRecurso>();
builder.Services.AddScoped<IValidadorAprobacion, ValidadorAprobacion>();
builder.Services.AddScoped<IReservaConsultaDa, ReservaConsultaDa>();
builder.Services.AddScoped<IReservaConsultaFlujo, ReservaConsultaFlujo>();
builder.Services.AddScoped<ITransaccionDa, TransaccionDa>();
builder.Services.AddScoped<IReservaDa, ReservaDa>();
builder.Services.AddScoped<IBitacoraReservaDa, BitacoraReservaDa>();
builder.Services.AddScoped<IReservaFlujo, ReservaFlujo>();
builder.Services.AddScoped<IValidadorLimitesReserva, ValidadorLimitesReserva>();
builder.Services.AddScoped<IValidadorSolapamientoReserva, ValidadorSolapamientoReserva>();
builder.Services.AddScoped<IValidadorTransicionEstado, ValidadorTransicionEstado>();
builder.Services.AddScoped<IAprobacionFlujo, AprobacionFlujo>();
builder.Services.AddScoped<IAprobacionDa, AprobacionDa>();

// Recepción, historial (bitácora) y tarea automática. Scoped por la misma razón: dependen del DbContext.
builder.Services.AddScoped<IRegistroUsoDa, RegistroUsoDa>();
builder.Services.AddScoped<IReservaSeguimientoDa, ReservaSeguimientoDa>();
builder.Services.AddScoped<IRegistroUsoFlujo, RegistroUsoFlujo>();
builder.Services.AddScoped<IHistorialReservaFlujo, HistorialReservaFlujo>();
builder.Services.AddScoped<ITareaReservasFlujo, TareaReservasFlujo>();
builder.Services.AddScoped<IValidadorDesactivacionRecurso, ValidadorDesactivacionRecurso>();

// Tarea en segundo plano (RN-05 y RN-08). Singleton por naturaleza de los servicios hospedados; como sus dependencias son
// Scoped, crea un alcance nuevo en cada ciclo con IServiceScopeFactory (nunca inyecta Flujo ni DA directamente).
builder.Services.AddHostedService<TareaReservasAutomaticas>();
// OpenAPI + Scalar, con el esquema Bearer para probar endpoints protegidos.
builder.Services.AddOpenApi(o => o.AddDocumentTransformer<EsquemaBearerTransformer>());

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages(); // 401/403 sin cuerpo también salen como ProblemDetails

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Permite usar WebApplicationFactory<Program> en las pruebas de integración.
public partial class Program;
