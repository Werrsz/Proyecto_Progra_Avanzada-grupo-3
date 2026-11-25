using System.ComponentModel.DataAnnotations;
using SistemasReserva.Web.Models.Api;

namespace SistemasReserva.Web.ViewModels;

/// <summary>Formulario de nueva reserva. Se valida aquí lo básico; las reglas de negocio (RN-01, RN-02, RN-03) las decide el API.</summary>
public class ReservaFormularioViewModel : IValidatableObject
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un recurso.")]
    public int IdRecurso { get; set; }

    [Display(Name = "Fecha")]
    [DataType(DataType.Date)]
    public DateOnly Fecha { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

    [Display(Name = "Hora de inicio")]
    public TimeOnly Desde { get; set; } = new(9, 0);

    [Display(Name = "Hora de fin")]
    public TimeOnly Hasta { get; set; } = new(10, 0);

    [Range(1, 10000, ErrorMessage = "Indique al menos un asistente.")]
    public int Asistentes { get; set; } = 1;

    [StringLength(500, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Motivo { get; set; }

    /// <summary>Solo para mostrar el recurso en la pantalla; no viene del formulario.</summary>
    public RecursoApi? Recurso { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Hasta <= Desde)
            yield return new ValidationResult("La hora de fin debe ser posterior a la de inicio.", [nameof(Hasta)]);
    }
}

/// <summary>Textos en español de los estados de una reserva.</summary>
public static class TextosReserva
{
    public static string Estado(EstadoReserva estado) => estado switch
    {
        EstadoReserva.Pendiente => "Pendiente de aprobación",
        EstadoReserva.Aprobada => "Aprobada",
        EstadoReserva.Rechazada => "Rechazada",
        EstadoReserva.Cancelada => "Cancelada",
        EstadoReserva.EnUso => "En uso",
        EstadoReserva.Completada => "Completada",
        EstadoReserva.NoShow => "No se presentó",
        _ => estado.ToString()
    };

    /// <summary>Clase de color (chip) para cada estado.</summary>
    public static string Chip(EstadoReserva estado) => estado switch
    {
        EstadoReserva.Aprobada or EstadoReserva.Completada => "chip-verde",
        EstadoReserva.Pendiente or EstadoReserva.EnUso => "chip-ambar",
        EstadoReserva.Rechazada or EstadoReserva.Cancelada or EstadoReserva.NoShow => "chip-rojo",
        _ => string.Empty
    };
}
