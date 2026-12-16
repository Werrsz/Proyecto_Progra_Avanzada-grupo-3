using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemasReserva.Web.Models;
using SistemasReserva.Web.Models.Api;
using SistemasReserva.Web.Seguridad;
using SistemasReserva.Web.Servicios;
using SistemasReserva.Web.ViewModels;

namespace SistemasReserva.Web.Controllers;

[Authorize]
public class HomeController(IApiRecursosCliente api, IApiReservasCliente apiReservas) : Controller
{
    public async Task<IActionResult> Index()
    {
        var recursos = await api.Listar();
        var ahora = DateTime.Now;

        return View(new InicioViewModel
        {
            TotalRecursos = recursos.Count,
            Activos = recursos.Count(r => r.Activo),
            ConAprobacion = recursos.Count(r => r.RequiereAprobacion),
            CapacidadTotal = recursos.Where(r => r.Activo).Sum(r => r.Capacidad),
            PorTipo = Enum.GetValues<TipoRecurso>()
                .Select(t => (t, recursos.Count(r => r.Tipo == t)))
                .ToList(),
            ProximosBloqueos = recursos
                .SelectMany(r => r.Bloqueos.Where(b => b.Fin >= ahora).Select(b => (r, b)))
                .OrderBy(x => x.b.Inicio)
                .Take(5)
                .ToList()
        });
    }

    [HttpGet]
    public async Task<JsonResult> EventosCalendario(int? anio, int? mes)
    {
        var hoy = DateTime.Today;
        var y = anio is >= 2000 and <= 2100 ? anio.Value : hoy.Year;
        var m = mes is >= 1 and <= 12 ? mes.Value : hoy.Month;
        var inicioMes = new DateTime(y, m, 1);
        var finMes = inicioMes.AddMonths(1);

        var eventos = new List<object>();

        var recursos = await api.Listar();
        foreach (var r in recursos)
        {
            foreach (var b in r.Bloqueos.Where(b => b.Inicio < finMes && b.Fin >= inicioMes))
            {
                eventos.Add(new
                {
                    tipo = "bloqueo",
                    titulo = $"Bloqueo: {r.Nombre}",
                    detalle = string.IsNullOrWhiteSpace(b.Motivo) ? "Mantenimiento" : b.Motivo,
                    inicio = b.Inicio.ToString("yyyy-MM-ddTHH:mm"),
                    fin = b.Fin.ToString("yyyy-MM-ddTHH:mm"),
                    url = Url.Action("Detalle", "Recursos", new { id = r.IdRecurso })
                });
            }
        }

        if (User.IsInRole(Roles.Usuario) || User.IsInRole(Roles.Aprobador) || User.IsInRole(Roles.Administrador))
        {
            var mias = await apiReservas.ListarMias(null, null, null, 1);
            foreach (var res in mias.Elementos.Where(res => res.Inicio < finMes && res.Fin >= inicioMes))
            {
                eventos.Add(new
                {
                    tipo = "reserva",
                    estado = TextosReserva.Estado(res.Estado),
                    titulo = res.RecursoNombre,
                    detalle = $"{res.Inicio:HH:mm} - {res.Fin:HH:mm} · {TextosReserva.Estado(res.Estado)}",
                    inicio = res.Inicio.ToString("yyyy-MM-ddTHH:mm"),
                    fin = res.Fin.ToString("yyyy-MM-ddTHH:mm"),
                    url = Url.Action("Detalle", "Reservas", new { id = res.IdReserva })
                });
            }
        }

        if (User.IsInRole(Roles.Aprobador))
        {
            var pendientes = await apiReservas.ListarPendientes(null, 1);
            foreach (var res in pendientes.Elementos.Where(res => res.Inicio < finMes && res.Fin >= inicioMes))
            {
                eventos.Add(new
                {
                    tipo = "pendiente",
                    titulo = $"Por aprobar: {res.RecursoNombre}",
                    detalle = $"{res.UsuarioNombre} · {res.Inicio:HH:mm} - {res.Fin:HH:mm}",
                    inicio = res.Inicio.ToString("yyyy-MM-ddTHH:mm"),
                    fin = res.Fin.ToString("yyyy-MM-ddTHH:mm"),
                    url = Url.Action("Detalle", "Reservas", new { id = res.IdReserva })
                });
            }
        }

        return Json(new { anio = y, mes = m, eventos });
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
