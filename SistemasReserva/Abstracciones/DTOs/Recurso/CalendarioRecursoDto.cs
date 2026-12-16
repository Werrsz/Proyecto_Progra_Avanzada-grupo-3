namespace Abstracciones.DTOs.Recurso;

public record HorarioDiaDto(DayOfWeek Dia, TimeOnly Apertura, TimeOnly Cierre);

public record BloqueCalendarioDto(
    DateTime Inicio,
    DateTime Fin,
    string Tipo,
    string Titulo,
    string? Estado);

public record CalendarioSemanaDto(
    int IdRecurso,
    string Codigo,
    string Nombre,
    DateOnly Lunes,
    DateOnly Domingo,
    List<HorarioDiaDto> Horarios,
    List<BloqueCalendarioDto> Ocupados);
