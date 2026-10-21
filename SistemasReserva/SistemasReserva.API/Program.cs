using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Interfaces.DA.IRolDA;
using Abstracciones.Interfaces.DA.IUsuarioDA;
using Abstracciones.Interfaces.Flujo.IRecursoFlujo;
using Abstracciones.Interfaces.Flujo.IRolFlujo;
using Abstracciones.Interfaces.Flujo.IUsuarioFlujo;
using DA.Contexto;
using DA.Implementaciones.RecursoDa;
using DA.Implementaciones.RolDa;
using DA.Implementaciones.UsuarioDa;
using Flujo.Implementaciones.RecursoFlujo;
using Flujo.Implementaciones.RolFlujo;
using Flujo.Implementaciones.UsuarioFlujo;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Base de datos (SQL Server en Docker)
builder.Services.AddDbContext<ContextoDb>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Inyección de dependencias - Capa DA
builder.Services.AddScoped<IUsuarioDa, UsuarioDa>();
builder.Services.AddScoped<IRolDa, RolDa>();
builder.Services.AddScoped<IRecursoDa, RecursoDa>();

// Inyección de dependencias - Capa Flujo
builder.Services.AddScoped<IUsuarioFlujo, UsuarioFlujo>();
builder.Services.AddScoped<IRolFlujo, RolFlujo>();
builder.Services.AddScoped<IRecursoFlujo, RecursoFlujo>();

// OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
