using System.ComponentModel.DataAnnotations;

namespace SistemasReserva.Web.Opciones;

public class ApiOpciones
{
    public const string Seccion = "Api";

    [Required, Url]
    public string UrlBase { get; set; } = string.Empty;
}
