using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemasReserva.Web.Models.Api;
using SistemasReserva.Web.Seguridad;
using SistemasReserva.Web.Servicios;
using SistemasReserva.Web.ViewModels;

namespace SistemasReserva.Web.Controllers;

/// <summary>Catálogo y gestión de recursos. Ver: cualquier usuario autenticado. Modificar: Administrador.</summary>
[Authorize]
public class RecursosController(IApiRecursosCliente api) : Controller
{
    // ---------------- Consulta ----------------

    public async Task<IActionResult> Index(string? busqueda, TipoRecurso? tipo, string orden = "codigo", int pagina = 1)
    {
        IEnumerable<RecursoApi> recursos = await api.Listar();

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            var texto = busqueda.Trim();
            recursos = recursos.Where(r =>
                r.Codigo.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                r.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                (r.Ubicacion?.Contains(texto, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        if (tipo is not null) recursos = recursos.Where(r => r.Tipo == tipo);

        // Los usuarios que no administran solo ven recursos activos.
        if (!User.IsInRole(Roles.Administrador)) recursos = recursos.Where(r => r.Activo);

        recursos = orden switch
        {
            "nombre" => recursos.OrderBy(r => r.Nombre),
            "capacidad_desc" => recursos.OrderByDescending(r => r.Capacidad),
            "tipo" => recursos.OrderBy(r => r.Tipo).ThenBy(r => r.Nombre),
            _ => recursos.OrderBy(r => r.Codigo)
        };

        var lista = recursos.ToList();
        var totalPaginas = Math.Max(1, (int)Math.Ceiling(lista.Count / (double)RecursosIndiceViewModel.TamanoPagina));
        pagina = Math.Clamp(pagina, 1, totalPaginas);

        return View(new RecursosIndiceViewModel
        {
            Recursos = lista.Skip((pagina - 1) * RecursosIndiceViewModel.TamanoPagina).Take(RecursosIndiceViewModel.TamanoPagina).ToList(),
            Busqueda = busqueda,
            Tipo = tipo,
            Orden = orden,
            Pagina = pagina,
            TotalPaginas = totalPaginas,
            TotalRegistros = lista.Count
        });
    }

    public async Task<IActionResult> Detalle(int id) => View(await ArmarDetalle(id));

    /// <summary>Consulta de disponibilidad (RN-02). Es una consulta, por eso usa GET.</summary>
    [HttpGet]
    public async Task<IActionResult> Disponibilidad(int id, DisponibilidadConsultaViewModel consulta)
    {
        var modelo = await ArmarDetalle(id);
        modelo.Consulta = consulta;
        if (ModelState.IsValid)
        {
            modelo.ResultadoConsulta = await api.ConsultarDisponibilidad(id,
                consulta.Fecha.ToDateTime(consulta.Desde), consulta.Fecha.ToDateTime(consulta.Hasta), consulta.Asistentes);
        }
        return View(nameof(Detalle), modelo);
    }

    // ---------------- Crear / editar / eliminar ----------------

    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Crear() =>
        View("Formulario", new RecursoFormularioViewModel { AprobadoresDisponibles = await OpcionesAprobadores() });

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Crear(RecursoFormularioViewModel modelo)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var creado = await api.Crear(new
                {
                    modelo.Codigo, modelo.Nombre, modelo.Tipo, modelo.Capacidad, modelo.Ubicacion,
                    modelo.RequiereAprobacion, IdAprobadores = modelo.IdAprobadores ?? []
                });
                TempData["Exito"] = $"Recurso {creado.Codigo} creado.";
                return RedirectToAction(nameof(Detalle), new { id = creado.IdRecurso });
            }
            catch (ApiException ex)
            {
                ModelState.AgregarErroresApi(ex);
            }
        }

        modelo.AprobadoresDisponibles = await OpcionesAprobadores(modelo.IdAprobadores);
        return View("Formulario", modelo);
    }

    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Editar(int id)
    {
        var r = await api.Obtener(id);
        return View("Formulario", new RecursoFormularioViewModel
        {
            IdRecurso = r.IdRecurso,
            Codigo = r.Codigo,
            Nombre = r.Nombre,
            Tipo = r.Tipo,
            Capacidad = r.Capacidad,
            Ubicacion = r.Ubicacion,
            RequiereAprobacion = r.RequiereAprobacion,
            Activo = r.Activo
        });
    }

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Editar(int id, RecursoFormularioViewModel modelo)
    {
        modelo.IdRecurso = id;
        if (ModelState.IsValid)
        {
            try
            {
                await api.Actualizar(id, new
                {
                    modelo.Codigo, modelo.Nombre, modelo.Tipo, modelo.Capacidad, modelo.Ubicacion,
                    modelo.RequiereAprobacion, modelo.Activo, modelo.ConfirmarDesactivacion
                });
                TempData["Exito"] = "Cambios guardados.";
                return RedirectToAction(nameof(Detalle), new { id });
            }
            catch (ApiException ex) when (ex.Problema.RequiereConfirmacion == true)
            {
                // RN-09: hay reservas activas futuras. Se vuelve al formulario pidiendo la confirmación explícita.
                modelo.RequiereConfirmacion = true;
                modelo.ReservasAfectadas = ex.Problema.ReservasAfectadas ?? 0;
                modelo.MensajeConfirmacion = ex.Message;
                ModelState.Remove(nameof(modelo.ConfirmarDesactivacion));
                modelo.ConfirmarDesactivacion = false;
            }
            catch (ApiException ex)
            {
                ModelState.AgregarErroresApi(ex);
            }
        }

        return View("Formulario", modelo);
    }

    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> Eliminar(int id) => View(await api.Obtener(id));

    [HttpPost, ActionName("Eliminar")]
    [Authorize(Roles = Roles.Administrador)]
    public async Task<IActionResult> ConfirmarEliminar(int id)
    {
        return await Ejecutar(async () =>
        {
            await api.Eliminar(id);
            TempData["Exito"] = "Recurso eliminado.";
        }, RedirectToAction(nameof(Index)), RedirectToAction(nameof(Detalle), new { id }));
    }

    // ---------------- Características, horarios, bloqueos y aprobadores ----------------

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    public Task<IActionResult> AsignarCaracteristica(int id, CaracteristicaAsignarViewModel modelo) =>
        EjecutarEnDetalle(id, () => api.AsignarCaracteristica(id, modelo.IdCaracteristica, modelo.Cantidad), "Característica asignada.");

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    public Task<IActionResult> QuitarCaracteristica(int id, int idCaracteristica) =>
        EjecutarEnDetalle(id, () => api.QuitarCaracteristica(id, idCaracteristica), "Característica quitada.");

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    public Task<IActionResult> CrearHorario(int id, HorarioFormularioViewModel modelo) =>
        EjecutarEnDetalle(id, () => api.CrearHorario(id, modelo.DiaSemana, modelo.HoraApertura, modelo.HoraCierre), "Horario agregado.");

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    public Task<IActionResult> EliminarHorario(int id, int idHorario) =>
        EjecutarEnDetalle(id, () => api.EliminarHorario(id, idHorario), "Horario eliminado.");

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    public Task<IActionResult> CrearBloqueo(int id, BloqueoFormularioViewModel modelo) =>
        EjecutarEnDetalle(id, () => api.CrearBloqueo(id, modelo.Inicio, modelo.Fin, modelo.Motivo), "Bloqueo registrado.");

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    public Task<IActionResult> EliminarBloqueo(int id, int idBloqueo) =>
        EjecutarEnDetalle(id, () => api.EliminarBloqueo(id, idBloqueo), "Bloqueo eliminado.");

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    public Task<IActionResult> AsignarAprobador(int id, int idUsuario) =>
        EjecutarEnDetalle(id, () => api.AsignarAprobador(id, idUsuario), "Aprobador asignado.");

    [HttpPost]
    [Authorize(Roles = Roles.Administrador)]
    public Task<IActionResult> QuitarAprobador(int id, int idUsuario) =>
        EjecutarEnDetalle(id, () => api.QuitarAprobador(id, idUsuario), "Aprobador quitado.");

    // ---------------- Auxiliares ----------------

    /// <summary>Ejecuta una acción contra el API y vuelve al detalle (Post-Redirect-Get) con un mensaje.</summary>
    private Task<IActionResult> EjecutarEnDetalle(int id, Func<Task> accion, string mensajeExito)
    {
        var detalle = RedirectToAction(nameof(Detalle), new { id });
        if (!ModelState.IsValid)
        {
            TempData["Error"] = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return Task.FromResult<IActionResult>(detalle);
        }

        return Ejecutar(async () =>
        {
            await accion();
            TempData["Exito"] = mensajeExito;
        }, detalle, detalle);
    }

    private async Task<IActionResult> Ejecutar(Func<Task> accion, IActionResult siExito, IActionResult siError)
    {
        try
        {
            await accion();
            return siExito;
        }
        catch (ApiException ex)
        {
            TempData["Error"] = ex.Problema.Errors is { Count: > 0 } errores
                ? string.Join(" ", errores.Values.SelectMany(m => m))
                : ex.Message;
            return siError;
        }
    }

    private async Task<RecursoDetalleViewModel> ArmarDetalle(int id)
    {
        var recurso = await api.Obtener(id);
        var modelo = new RecursoDetalleViewModel { Recurso = recurso };

        if (User.IsInRole(Roles.Administrador))
        {
            var asignadas = recurso.Caracteristicas.Select(c => c.IdCaracteristica).ToHashSet();
            modelo.CaracteristicasDisponibles = (await api.ListarCaracteristicas())
                .Where(c => !asignadas.Contains(c.IdCaracteristica))
                .Select(c => new SelectListItem(c.Nombre, c.IdCaracteristica.ToString()))
                .ToList();

            var aprobadores = recurso.Aprobadores.Select(a => a.IdUsuario).ToHashSet();
            modelo.AprobadoresDisponibles = (await OpcionesAprobadores())
                .Where(o => !aprobadores.Contains(int.Parse(o.Value)))
                .ToList();
        }

        return modelo;
    }

    private async Task<List<SelectListItem>> OpcionesAprobadores(IEnumerable<int>? seleccionados = null)
    {
        var marcados = seleccionados?.ToHashSet() ?? [];
        return (await api.ListarUsuarios())
            .Where(u => u.Rol == Roles.Aprobador && u.Activo)
            .Select(u => new SelectListItem($"{u.Nombre} ({u.Correo})", u.IdUsuario.ToString(), marcados.Contains(u.IdUsuario)))
            .ToList();
    }
}
