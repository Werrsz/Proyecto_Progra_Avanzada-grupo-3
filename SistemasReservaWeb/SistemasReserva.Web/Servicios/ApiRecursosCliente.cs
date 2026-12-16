using System.Globalization;
using SistemasReserva.Web.Models.Api;

namespace SistemasReserva.Web.Servicios;

public interface IApiRecursosCliente
{
    Task<List<RecursoApi>> Listar();
    Task<RecursoApi> Obtener(int idRecurso);
    Task<RecursoApi> Crear(object recurso);
    Task<RecursoApi> Actualizar(int idRecurso, object recurso);
    Task Eliminar(int idRecurso);

    Task<List<CaracteristicaApi>> ListarCaracteristicas();
    Task<List<UsuarioApi>> ListarUsuarios();

    Task AsignarCaracteristica(int idRecurso, int idCaracteristica, int cantidad);
    Task QuitarCaracteristica(int idRecurso, int idCaracteristica);
    Task CrearHorario(int idRecurso, DayOfWeek dia, TimeOnly apertura, TimeOnly cierre);
    Task EliminarHorario(int idRecurso, int idHorario);
    Task CrearBloqueo(int idRecurso, DateTime inicio, DateTime fin, string motivo);
    Task EliminarBloqueo(int idRecurso, int idBloqueo);
    Task AsignarAprobador(int idRecurso, int idUsuario);
    Task QuitarAprobador(int idRecurso, int idUsuario);

    Task<DisponibilidadApi> ConsultarDisponibilidad(int idRecurso, DateTime inicio, DateTime fin, int asistentes);
    Task<CalendarioSemanaApi> ObtenerCalendario(int idRecurso, DateOnly? fecha = null);
}

/// <summary>Cliente tipado de recursos. TokenJwtHandler le agrega el Bearer a cada petición.</summary>
public class ApiRecursosCliente(HttpClient http) : ApiClienteBase(http), IApiRecursosCliente
{
    private const string Ruta = "api/recurso";

    public Task<List<RecursoApi>> Listar() => GetAsync<List<RecursoApi>>(Ruta);
    public Task<RecursoApi> Obtener(int idRecurso) => GetAsync<RecursoApi>($"{Ruta}/{idRecurso}");
    public Task<RecursoApi> Crear(object recurso) => PostAsync<RecursoApi>(Ruta, recurso);
    public Task<RecursoApi> Actualizar(int idRecurso, object recurso) => PutAsync<RecursoApi>($"{Ruta}/{idRecurso}", recurso);
    public Task Eliminar(int idRecurso) => DeleteAsync($"{Ruta}/{idRecurso}");

    public Task<List<CaracteristicaApi>> ListarCaracteristicas() => GetAsync<List<CaracteristicaApi>>("api/caracteristica");
    public Task<List<UsuarioApi>> ListarUsuarios() => GetAsync<List<UsuarioApi>>("api/usuario");

    public Task AsignarCaracteristica(int idRecurso, int idCaracteristica, int cantidad) =>
        PostAsync<RecursoCaracteristicaApi>($"{Ruta}/{idRecurso}/caracteristicas", new { idCaracteristica, cantidad });

    public Task QuitarCaracteristica(int idRecurso, int idCaracteristica) =>
        DeleteAsync($"{Ruta}/{idRecurso}/caracteristicas/{idCaracteristica}");

    public Task CrearHorario(int idRecurso, DayOfWeek dia, TimeOnly apertura, TimeOnly cierre) =>
        PostAsync<HorarioApi>($"{Ruta}/{idRecurso}/horarios", new { diaSemana = dia, horaApertura = apertura, horaCierre = cierre });

    public Task EliminarHorario(int idRecurso, int idHorario) => DeleteAsync($"{Ruta}/{idRecurso}/horarios/{idHorario}");

    public Task CrearBloqueo(int idRecurso, DateTime inicio, DateTime fin, string motivo) =>
        PostAsync<BloqueoApi>($"{Ruta}/{idRecurso}/bloqueos", new { inicio, fin, motivo });

    public Task EliminarBloqueo(int idRecurso, int idBloqueo) => DeleteAsync($"{Ruta}/{idRecurso}/bloqueos/{idBloqueo}");

    public Task AsignarAprobador(int idRecurso, int idUsuario) =>
        PostAsync<AprobadorApi>($"{Ruta}/{idRecurso}/aprobadores", new { idUsuario });

    public Task QuitarAprobador(int idRecurso, int idUsuario) => DeleteAsync($"{Ruta}/{idRecurso}/aprobadores/{idUsuario}");

    public Task<DisponibilidadApi> ConsultarDisponibilidad(int idRecurso, DateTime inicio, DateTime fin, int asistentes) =>
        GetAsync<DisponibilidadApi>(
            $"{Ruta}/{idRecurso}/disponibilidad?inicio={Formato(inicio)}&fin={Formato(fin)}&asistentes={asistentes}");

    public Task<CalendarioSemanaApi> ObtenerCalendario(int idRecurso, DateOnly? fecha = null) =>
        GetAsync<CalendarioSemanaApi>(fecha is { } f
            ? $"{Ruta}/{idRecurso}/calendario?fecha={f:yyyy-MM-dd}"
            : $"{Ruta}/{idRecurso}/calendario");

    private static string Formato(DateTime fecha) =>
        Uri.EscapeDataString(fecha.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture));
}
