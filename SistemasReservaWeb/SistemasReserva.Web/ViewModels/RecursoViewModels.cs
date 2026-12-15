using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemasReserva.Web.Models.Api;

namespace SistemasReserva.Web.ViewModels;

public class RecursosIndiceViewModel
{
    public const int TamanoPagina = 9;

    public List<RecursoApi> Recursos { get; set; } = [];
    public string? Busqueda { get; set; }
    public TipoRecurso? Tipo { get; set; }
    public string Orden { get; set; } = "codigo";
    public int Pagina { get; set; } = 1;
    public int TotalPaginas { get; set; }
    public int TotalRegistros { get; set; }

    public static readonly SelectListItem[] OpcionesOrden =
    [
        new("Código", "codigo"),
        new("Nombre", "nombre"),
        new("Capacidad (mayor a menor)", "capacidad_desc"),
        new("Tipo", "tipo")
    ];
}

public class RecursoFormularioViewModel
{
    public int IdRecurso { get; set; }

    [Required(ErrorMessage = "El código es obligatorio.")]
    [StringLength(20, ErrorMessage = "Máximo {1} caracteres.")]
    [Display(Name = "Código")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150, ErrorMessage = "Máximo {1} caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    public TipoRecurso Tipo { get; set; }

    [Range(1, 1000, ErrorMessage = "La capacidad debe estar entre {1} y {2}.")]
    public int Capacidad { get; set; } = 1;

    [StringLength(200, ErrorMessage = "Máximo {1} caracteres.")]
    [Display(Name = "Ubicación")]
    public string? Ubicacion { get; set; }

    [Display(Name = "Requiere aprobación")]
    public bool RequiereAprobacion { get; set; }

    public bool Activo { get; set; } = true;

    /// <summary>RN-09: el administrador confirma desactivar un recurso que tiene reservas activas futuras.</summary>
    [Display(Name = "Confirmo la desactivación")]
    public bool ConfirmarDesactivacion { get; set; }

    /// <summary>Solo para mostrar: el API pidió confirmación (RN-09).</summary>
    public bool RequiereConfirmacion { get; set; }
    public int ReservasAfectadas { get; set; }
    public string? MensajeConfirmacion { get; set; }

    /// <summary>
    /// Solo al crear: aprobadores responsables (RN-09). Al editar se gestionan en el detalle.
    /// Es anulable para que MVC no la marque como obligatoria; la regla la valida el API.
    /// </summary>
    [Display(Name = "Aprobadores responsables")]
    public List<int>? IdAprobadores { get; set; }

    public List<SelectListItem> AprobadoresDisponibles { get; set; } = [];

    public bool EsEdicion => IdRecurso > 0;
}

public class RecursoDetalleViewModel
{
    public required RecursoApi Recurso { get; init; }
    public List<SelectListItem> CaracteristicasDisponibles { get; set; } = [];
    public List<SelectListItem> AprobadoresDisponibles { get; set; } = [];
    public DisponibilidadConsultaViewModel Consulta { get; set; } = new();
    public DisponibilidadApi? ResultadoConsulta { get; set; }
}

public class DisponibilidadConsultaViewModel
{
    [Display(Name = "Fecha")]
    [DataType(DataType.Date)]
    public DateOnly Fecha { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

    [Display(Name = "Desde")]
    public TimeOnly Desde { get; set; } = new(9, 0);

    [Display(Name = "Hasta")]
    public TimeOnly Hasta { get; set; } = new(10, 0);

    [Range(1, 1000)]
    public int Asistentes { get; set; } = 1;
}

public class HorarioFormularioViewModel
{
    [Display(Name = "Día")]
    public DayOfWeek DiaSemana { get; set; } = DayOfWeek.Monday;

    [Display(Name = "Apertura")]
    public TimeOnly HoraApertura { get; set; } = new(7, 0);

    [Display(Name = "Cierre")]
    public TimeOnly HoraCierre { get; set; } = new(21, 0);
}

public class BloqueoFormularioViewModel
{
    [Display(Name = "Inicio")]
    public DateTime Inicio { get; set; } = DateTime.Today.AddDays(1).AddHours(8);

    [Display(Name = "Fin")]
    public DateTime Fin { get; set; } = DateTime.Today.AddDays(1).AddHours(12);

    [Required(ErrorMessage = "Indique el motivo.")]
    [StringLength(250)]
    public string Motivo { get; set; } = string.Empty;
}

public class CaracteristicaAsignarViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una característica.")]
    public int IdCaracteristica { get; set; }

    [Range(1, 1000)]
    public int Cantidad { get; set; } = 1;
}
