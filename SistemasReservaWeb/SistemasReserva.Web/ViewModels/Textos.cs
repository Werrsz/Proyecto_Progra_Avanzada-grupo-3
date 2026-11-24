using SistemasReserva.Web.Models.Api;

namespace SistemasReserva.Web.ViewModels;

/// <summary>Textos en español para enums mostrados en las vistas.</summary>
public static class Textos
{
    private static readonly string[] Dias = ["Domingo", "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado"];

    public static string Dia(DayOfWeek dia) => Dias[(int)dia];

    public static string Tipo(TipoRecurso tipo) => tipo switch
    {
        TipoRecurso.Sala => "Sala",
        TipoRecurso.Laboratorio => "Laboratorio",
        TipoRecurso.EquipoAudiovisual => "Equipo audiovisual",
        _ => tipo.ToString()
    };

    public static IEnumerable<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> OpcionesTipo() =>
        Enum.GetValues<TipoRecurso>().Select(t => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(Tipo(t), t.ToString()));

    // Lunes primero, como se usa en Costa Rica.
    public static IEnumerable<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> OpcionesDia() =>
        new[] { 1, 2, 3, 4, 5, 6, 0 }.Select(d => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(Dias[d], ((DayOfWeek)d).ToString()));
}
