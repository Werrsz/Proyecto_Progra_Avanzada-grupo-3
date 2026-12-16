using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemasReserva.Web.Models.Api;

namespace SistemasReserva.Web.ViewModels;

public class SancionesViewModel
{
    public required PaginaApi<SancionApi> Sanciones { get; init; }
    public required List<RegistroRevisionApi> RegistrosParaRevision { get; init; }
    public EstadoSancion? Estado { get; init; }
}

/// <summary>Formulario de sanción manual (HU-15). El administrador sale de la sesión y el sancionado, del registro de uso.</summary>
public class SancionManualFormularioViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione la devolución que origina la sanción.")]
    [Display(Name = "Devolución")]
    public int IdRegistro { get; set; }

    [Required(ErrorMessage = "El motivo es obligatorio."), StringLength(500, ErrorMessage = "El motivo admite máximo {1} caracteres.")]
    [Display(Name = "Motivo")]
    public string Motivo { get; set; } = string.Empty;

    [Range(1, 365, ErrorMessage = "La duración debe estar entre {1} y {2} días.")]
    [Display(Name = "Duración (días)")]
    public int DuracionDias { get; set; }
}

public static class TextosSancion
{
    public static string Estado(EstadoSancion estado) => estado.ToString();

    public static string Chip(EstadoSancion estado) => estado switch
    {
        EstadoSancion.Activa => "chip-rojo",
        EstadoSancion.Levantada => "chip-ambar",
        _ => "chip-verde"
    };

    public static string Tipo(TipoSancion tipo) => tipo == TipoSancion.Automatica ? "Automática" : "Manual";

    public static IEnumerable<SelectListItem> Estados(EstadoSancion? seleccionado) =>
        Enum.GetValues<EstadoSancion>().Select(e => new SelectListItem(Estado(e), e.ToString(), e == seleccionado));
}
