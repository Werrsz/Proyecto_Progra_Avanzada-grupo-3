using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemasReserva.Web.Models.Api;

namespace SistemasReserva.Web.ViewModels;

public class RecepcionViewModel
{
    public required PaginaApi<ReservaApi> Entregas { get; init; }
    public required PaginaApi<ReservaApi> Devoluciones { get; init; }
    public string? Busqueda { get; init; }
}

/// <summary>
/// Datos del formulario de devolución. La reserva viaja en la ruta y quien registra sale de la sesión, así que no hay
/// más campos que enlazar (evita el over-posting). La observación obligatoria se valida aquí y también en el API.
/// </summary>
public class DevolucionFormularioViewModel : IValidatableObject
{
    [Display(Name = "Estado de la devolución")]
    public EstadoDevolucion Estado { get; set; } = EstadoDevolucion.Conforme;

    [StringLength(500, ErrorMessage = "La observación admite máximo {1} caracteres.")]
    [Display(Name = "Observación")]
    public string? Observacion { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Estado != EstadoDevolucion.Conforme && string.IsNullOrWhiteSpace(Observacion))
            yield return new ValidationResult(
                "La observación es obligatoria cuando la devolución es Dañada o Incompleta.", [nameof(Observacion)]);
    }
}

/// <summary>Textos en español de la devolución.</summary>
public static class TextosDevolucion
{
    public static string Estado(EstadoDevolucion estado) => estado switch
    {
        EstadoDevolucion.Conforme => "Conforme",
        EstadoDevolucion.Danado => "Dañado",
        EstadoDevolucion.Incompleto => "Incompleto",
        _ => estado.ToString()
    };

    public static string Chip(EstadoDevolucion estado) => estado == EstadoDevolucion.Conforme ? "chip-verde" : "chip-rojo";

    public static IEnumerable<SelectListItem> Opciones() =>
        Enum.GetValues<EstadoDevolucion>().Select(e => new SelectListItem(Estado(e), e.ToString()));
}
