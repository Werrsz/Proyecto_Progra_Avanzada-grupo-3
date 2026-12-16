using Abstracciones.DTOs.Sancion;
using Abstracciones.Enums;
using Abstracciones.Interfaces.Flujo.ICalendarioFlujo;
using Abstracciones.Interfaces.Flujo.IRecursoFlujo;
using Abstracciones.Interfaces.Flujo.ISancionFlujo;
using Abstracciones.Interfaces.Flujo.IValidadores;

namespace SistemasReserva.API.Endpoints;

/// <summary>
/// Endpoints de tablero en Minimal API (MapGet / MapPost, Sec. 5 Sem. 5). No contienen lógica de negocio:
/// reciben la petición, delegan en Flujo y devuelven la respuesta HTTP.
/// </summary>
public static class TableroEndpoints
{
    public record ConsultaRapidaDto(int IdRecurso, DateTime Inicio, DateTime Fin, int Asistentes = 1);

    public static void MapTableroEndpoints(this IEndpointRouteBuilder rutas)
    {
        var grupo = rutas.MapGroup("/api/tablero").RequireAuthorization();

        grupo.MapGet("/resumen", async (IRecursoFlujo recursoFlujo, ISancionFlujo sancionFlujo) =>
        {
            var recursos = await recursoFlujo.ListarTodos();
            var sancionesActivas = await sancionFlujo.Listar(new SancionFiltroDto { Estado = EstadoSancion.Activa, Pagina = 1, Tamano = 1 });

            return Results.Ok(new
            {
                TotalRecursos = recursos.Count,
                RecursosActivos = recursos.Count(r => r.Activo),
                RequierenAprobacion = recursos.Count(r => r.RequiereAprobacion),
                CapacidadTotal = recursos.Where(r => r.Activo).Sum(r => r.Capacidad),
                SancionesActivas = sancionesActivas.Total
            });
        }).WithTags("Tablero");

        grupo.MapGet("/ocupacion/{codigo:codigoRecurso}", async (string codigo, DateOnly? fecha, IRecursoFlujo recursoFlujo, ICalendarioFlujo calendarioFlujo) =>
        {
            var recursos = await recursoFlujo.ListarTodos();
            var recurso = recursos.FirstOrDefault(r => string.Equals(r.Codigo, codigo, StringComparison.OrdinalIgnoreCase));
            if (recurso is null) return Results.NotFound(new { detalle = $"No existe un recurso con código {codigo}." });

            return Results.Ok(await calendarioFlujo.ObtenerSemana(recurso.IdRecurso, fecha));
        }).WithTags("Tablero");

        grupo.MapPost("/disponibilidad-rapida", async (ConsultaRapidaDto consulta, IValidadorDisponibilidadRecurso validador) =>
            Results.Ok(await validador.Evaluar(consulta.IdRecurso, consulta.Inicio, consulta.Fin, consulta.Asistentes)))
            .WithTags("Tablero");
    }
}
