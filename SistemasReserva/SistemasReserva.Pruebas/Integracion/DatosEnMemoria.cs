using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IBitacoraReservaDA;
using Abstracciones.Interfaces.DA.IRecursoDA;
using Abstracciones.Interfaces.DA.IRegistroUsoDA;
using Abstracciones.Interfaces.DA.IReservaConsultaDA;
using Abstracciones.Interfaces.DA.IReservaDA;
using Abstracciones.Interfaces.DA.IReservaSeguimientoDA;
using Abstracciones.Interfaces.DA.ITransaccionDA;
using Abstracciones.Interfaces.DA.IUsuarioDA;
using Abstracciones.Interfaces.DA.IAprobacionDA;
using Abstracciones.Interfaces.DA.IReporteDA;
using Abstracciones.Interfaces.DA.ISancionDA;
using Abstracciones.Modelos;
using Abstracciones.Modelos.Reportes;

namespace SistemasReserva.Pruebas.Integracion;

/// <summary>
/// Almacén en memoria compartido por los dobles de la capa DA. Las pruebas de integración usan el API real
/// (controladores, JWT, autorización, manejador de excepciones y Flujo) pero sin SQL Server, así corren igual
/// en el CI y en cualquier computadora. Cada prueba crea sus propios datos con ids únicos.
/// </summary>
public sealed class DatosEnMemoria
{
    public const string Contrasena = "Reservas#2026";

    private int _siguienteReserva = 1000;

    public List<Usuario> Usuarios { get; } = [];
    public List<Reserva> Reservas { get; } = [];
    public List<BitacoraReserva> Bitacora { get; } = [];
    public List<Aprobacion> Aprobaciones { get; } = [];
    public List<RegistroDeUso> Registros { get; } = [];
    public List<Recurso> Recursos { get; } = [];
    public List<Sancion> Sanciones { get; } = [];
    public Dictionary<int, int> ReservasFuturasPorRecurso { get; } = [];

    /// <summary>Si es verdadero, el próximo cambio de estado falla como si otro usuario hubiera modificado la reserva (409).</summary>
    public bool SimularConflicto { get; set; }

    public Reserva NuevaReserva(EstadoReserva estado, DateTime inicio)
    {
        var reserva = new Reserva
        {
            IdReserva = Interlocked.Increment(ref _siguienteReserva),
            IdRecurso = 1,
            IdUsuarioSolicita = 3,
            FechaInicio = inicio,
            FechaFin = inicio.AddHours(1),
            Asistentes = 4,
            Estado = estado,
            FechaCreacion = DateTime.UtcNow,
            Version = [1, 2, 3]
        };
        lock (Reservas) Reservas.Add(reserva);
        return reserva;
    }
}

internal sealed class UsuarioDaEnMemoria(DatosEnMemoria datos) : IUsuarioDa
{
    public Task<List<Usuario>> ListarTodos() => Task.FromResult(datos.Usuarios.ToList());
    public Task<Usuario?> ObtenerUsuario(int idUsuario) => Task.FromResult(datos.Usuarios.FirstOrDefault(u => u.IdUsuario == idUsuario));
    public Task<Usuario?> ObtenerPorCorreo(string correo) => Task.FromResult(datos.Usuarios.FirstOrDefault(u => u.Correo == correo));
    public Task<bool> ExisteCorreo(string correo, int? excluirIdUsuario = null) => throw new NotSupportedException();
    public Task<bool> ExisteIdentificacion(string identificacion, int? excluirIdUsuario = null) => throw new NotSupportedException();
    public Task<Usuario> CrearUsuario(Usuario usuario) => throw new NotSupportedException();
    public Task<Usuario?> ModificarUsuario(int idUsuario, Usuario usuario) => throw new NotSupportedException();
    public Task<bool> EliminarUsuario(int idUsuario) => throw new NotSupportedException();
}

internal sealed class ReservaDaEnMemoria(DatosEnMemoria datos) : IReservaDa
{
    public Task<Reserva?> ObtenerReserva(int idReserva) =>
        Task.FromResult(datos.Reservas.FirstOrDefault(r => r.IdReserva == idReserva));

    public Task<Reserva> CrearReserva(Reserva reserva) => throw new NotSupportedException();
    public Task BloquearRecurso(int idRecurso) => Task.CompletedTask;
    public Task<List<Reserva>> ListarBloqueantesDelDia(int idRecurso, DateTime dia) => throw new NotSupportedException();
    public Task<int> ContarActivas(int idUsuario, DateTime desde, DateTime hasta) => throw new NotSupportedException();

    public Task<Reserva?> ActualizarEstado(int idReserva, EstadoReserva nuevoEstado, byte[]? versionEsperada)
    {
        var reserva = datos.Reservas.FirstOrDefault(r => r.IdReserva == idReserva);
        if (reserva is null) return Task.FromResult<Reserva?>(null);

        // Mismo comportamiento que el DA real cuando RowVersion no coincide.
        if (datos.SimularConflicto)
            throw new ConflictoException("La reserva fue modificada por otro usuario. Recargue la página e intente de nuevo.");

        reserva.Estado = nuevoEstado;
        return Task.FromResult<Reserva?>(reserva);
    }
}

internal sealed class BitacoraDaEnMemoria(DatosEnMemoria datos) : IBitacoraReservaDa
{
    public Task<BitacoraReserva> Registrar(BitacoraReserva registro)
    {
        lock (datos.Bitacora)
        {
            registro.IdBitacora = datos.Bitacora.Count + 1;
            registro.Usuario ??= datos.Usuarios.FirstOrDefault(u => u.IdUsuario == registro.IdUsuario);
            datos.Bitacora.Add(registro);
        }
        return Task.FromResult(registro);
    }

    public Task<List<BitacoraReserva>> ListarPorReserva(int idReserva) =>
        Task.FromResult(datos.Bitacora.Where(b => b.IdReserva == idReserva).OrderBy(b => b.Fecha).ThenBy(b => b.IdBitacora).ToList());
}

internal sealed class AprobacionDaEnMemoria(DatosEnMemoria datos) : IAprobacionDa
{
    public Task<Aprobacion> Registrar(Aprobacion aprobacion) => throw new NotSupportedException();

    public Task<List<Aprobacion>> ListarPorReserva(int idReserva) =>
        Task.FromResult(datos.Aprobaciones.Where(a => a.IdReserva == idReserva).OrderBy(a => a.Fecha).ToList());
}

internal sealed class RegistroUsoDaEnMemoria(DatosEnMemoria datos) : IRegistroUsoDa
{
    public Task<RegistroDeUso> Registrar(RegistroDeUso registro)
    {
        lock (datos.Registros)
        {
            registro.IdRegistro = datos.Registros.Count + 1;
            registro.UsuarioRecepcion = datos.Usuarios.FirstOrDefault(u => u.IdUsuario == registro.IdUsuarioRecepcion);
            datos.Registros.Add(registro);
        }
        return Task.FromResult(registro);
    }

    public Task<RegistroDeUso?> ObtenerPorReserva(int idReserva) =>
        Task.FromResult(datos.Registros.FirstOrDefault(r => r.IdReserva == idReserva));

    public Task<RegistroDeUso?> ObtenerPorId(int idRegistro)
    {
        var r = datos.Registros.FirstOrDefault(x => x.IdRegistro == idRegistro);
        if (r is not null)
        {
            r.Reserva ??= datos.Reservas.FirstOrDefault(res => res.IdReserva == r.IdReserva);
        }
        return Task.FromResult(r);
    }

    public Task<List<RegistroDeUso>> ListarParaRevision()
    {
        var sancionados = datos.Sanciones.Where(s => s.IdRegistro is not null).Select(s => s.IdRegistro!.Value).ToHashSet();
        var lista = datos.Registros
            .Where(r => r.RequiereRevision && !sancionados.Contains(r.IdRegistro))
            .OrderByDescending(r => r.Devolucion)
            .ToList();
        foreach (var r in lista)
        {
            r.Reserva ??= datos.Reservas.FirstOrDefault(res => res.IdReserva == r.IdReserva);
            if (r.Reserva is not null)
            {
                r.Reserva.Usuario ??= datos.Usuarios.FirstOrDefault(u => u.IdUsuario == r.Reserva.IdUsuarioSolicita);
                r.Reserva.Recurso ??= datos.Recursos.FirstOrDefault(rec => rec.IdRecurso == r.Reserva.IdRecurso);
            }
        }
        return Task.FromResult(lista);
    }

    public Task<RegistroDeUso?> RegistrarDevolucion(
        int idRegistro, DateTime devolucion, EstadoDevolucion estado, string? observacion, bool requiereRevision)
    {
        var registro = datos.Registros.FirstOrDefault(r => r.IdRegistro == idRegistro);
        if (registro is null) return Task.FromResult<RegistroDeUso?>(null);

        registro.Devolucion = devolucion;
        registro.EstadoDevolucion = estado;
        registro.Observacion = observacion;
        registro.RequiereRevision = requiereRevision;
        return Task.FromResult<RegistroDeUso?>(registro);
    }
}

internal sealed class ReservaConsultaDaEnMemoria(DatosEnMemoria datos) : IReservaConsultaDa
{
    public Task<(List<Reserva> Elementos, int Total)> Listar(ReservaConsulta c)
    {
        var consulta = datos.Reservas.Where(r => c.Estado is null || r.Estado == c.Estado);
        var total = consulta.Count();
        var pagina = (c.Ascendente ? consulta.OrderBy(r => r.FechaInicio) : consulta.OrderByDescending(r => r.FechaInicio))
            .Skip((c.Pagina - 1) * c.Tamano).Take(c.Tamano).ToList();
        return Task.FromResult((pagina, total));
    }

    public Task<List<Reserva>> ListarHistorialParaMl() =>
        Task.FromResult(datos.Reservas
            .Where(r => r.Estado == EstadoReserva.Completada || r.Estado == EstadoReserva.NoShow)
            .OrderBy(r => r.FechaInicio)
            .ToList());

    public Task<List<Reserva>> ListarOcupadasEnRango(int idRecurso, DateTime desde, DateTime hastaExclusivo) =>
        Task.FromResult(datos.Reservas
            .Where(r => r.IdRecurso == idRecurso
                        && (r.Estado == EstadoReserva.Aprobada || r.Estado == EstadoReserva.EnUso)
                        && r.FechaInicio < hastaExclusivo
                        && r.FechaFin > desde)
            .OrderBy(r => r.FechaInicio)
            .ToList());
}

internal sealed class ReservaSeguimientoDaEnMemoria(DatosEnMemoria datos) : IReservaSeguimientoDa
{
    public Task<List<int>> ListarAprobadasConInicioAnteriorA(DateTime limite) => throw new NotSupportedException();
    public Task<List<int>> ListarPendientesConInicioHasta(DateTime ahora) => throw new NotSupportedException();

    public Task<int> ContarActivasFuturasDeRecurso(int idRecurso, DateTime desde) =>
        Task.FromResult(datos.ReservasFuturasPorRecurso.GetValueOrDefault(idRecurso));
}

internal sealed class RecursoDaEnMemoria(DatosEnMemoria datos) : IRecursoDa
{
    public Task<List<Recurso>> ListarTodos() => Task.FromResult(datos.Recursos.ToList());
    public Task<Recurso?> ObtenerRecurso(int idRecurso) => Task.FromResult(datos.Recursos.FirstOrDefault(r => r.IdRecurso == idRecurso));
    public Task<bool> ExisteCodigo(string codigo, int? excluirIdRecurso = null) =>
        Task.FromResult(datos.Recursos.Any(r => r.Codigo == codigo && r.IdRecurso != excluirIdRecurso));
    public Task<Recurso> CrearRecurso(Recurso recurso) => throw new NotSupportedException();
    public Task<bool> EliminarRecurso(int idRecurso) => throw new NotSupportedException();

    public Task<Recurso?> ModificarRecurso(int idRecurso, Recurso recurso)
    {
        var existente = datos.Recursos.FirstOrDefault(r => r.IdRecurso == idRecurso);
        if (existente is null) return Task.FromResult<Recurso?>(null);

        existente.Codigo = recurso.Codigo;
        existente.Nombre = recurso.Nombre;
        existente.Tipo = recurso.Tipo;
        existente.Capacidad = recurso.Capacidad;
        existente.RequiereAprobacion = recurso.RequiereAprobacion;
        existente.Activo = recurso.Activo;
        return Task.FromResult<Recurso?>(existente);
    }
}

/// <summary>Sin base de datos no hay nada que revertir: la "transacción" solo ejecuta la operación.</summary>
internal sealed class TransaccionDaEnMemoria : ITransaccionDa
{
    public Task<T> Ejecutar<T>(Func<Task<T>> operacion) => operacion();
}

internal sealed class SancionDaEnMemoria(DatosEnMemoria datos) : ISancionDa
{
    public Task<Sancion> Crear(Sancion sancion)
    {
        lock (datos.Sanciones)
        {
            sancion.IdSancion = datos.Sanciones.Count + 1;
            datos.Sanciones.Add(sancion);
        }
        return Task.FromResult(sancion);
    }

    public Task<Sancion?> Obtener(int idSancion)
    {
        lock (datos.Sanciones)
        {
            var s = datos.Sanciones.FirstOrDefault(x => x.IdSancion == idSancion);
            if (s is not null) CompletarNavegacion(s);
            return Task.FromResult(s);
        }
    }

    public Task<Sancion?> ObtenerActiva(int idUsuario, DateTime ahora)
    {
        lock (datos.Sanciones)
        {
            return Task.FromResult(datos.Sanciones
                .Where(s => s.IdSancionado == idUsuario && s.Activo && s.FechaFin > ahora)
                .OrderByDescending(s => s.FechaFin)
                .FirstOrDefault());
        }
    }

    public Task<Sancion?> ObtenerUltimaAutomatica(int idUsuario)
    {
        lock (datos.Sanciones)
        {
            return Task.FromResult(datos.Sanciones
                .Where(s => s.IdSancionado == idUsuario && s.Tipo == TipoSancion.Automatica)
                .OrderByDescending(s => s.FechaInicio)
                .FirstOrDefault());
        }
    }

    public Task<bool> ExistePorRegistro(int idRegistro)
    {
        lock (datos.Sanciones)
            return Task.FromResult(datos.Sanciones.Any(s => s.IdRegistro == idRegistro));
    }

    public Task<(List<Sancion> Elementos, int Total)> Listar(SancionConsulta consulta)
    {
        lock (datos.Sanciones)
        {
            IEnumerable<Sancion> q = datos.Sanciones;
            q = consulta.Estado switch
            {
                EstadoSancion.Activa => q.Where(s => s.Activo && s.FechaFin > consulta.Ahora),
                EstadoSancion.Vencida => q.Where(s => s.IdUsuarioLevanto is null && (!s.Activo || s.FechaFin <= consulta.Ahora)),
                EstadoSancion.Levantada => q.Where(s => s.IdUsuarioLevanto is not null),
                _ => q
            };
            var lista = q.OrderByDescending(s => s.FechaInicio).ThenByDescending(s => s.IdSancion).ToList();
            var total = lista.Count;
            var pagina = lista.Skip((consulta.Pagina - 1) * consulta.Tamano).Take(consulta.Tamano).ToList();
            foreach (var s in pagina) CompletarNavegacion(s);
            return Task.FromResult((pagina, total));
        }
    }

    public Task<int> ContarAusencias(int idUsuario, DateTime desde) =>
        Task.FromResult(datos.Reservas.Count(r => r.IdUsuarioSolicita == idUsuario && r.Estado == EstadoReserva.NoShow && r.FechaInicio >= desde));

    public Task<List<int>> ListarUsuariosConAusencias(DateTime desde, int minimo, DateTime ahora) =>
        Task.FromResult(new List<int>());

    public Task<List<int>> ListarVencidas(DateTime ahora)
    {
        lock (datos.Sanciones)
            return Task.FromResult(datos.Sanciones.Where(s => s.Activo && s.FechaFin <= ahora).Select(s => s.IdSancion).ToList());
    }

    public Task<bool> Vencer(int idSancion, DateTime ahora)
    {
        lock (datos.Sanciones)
        {
            var s = datos.Sanciones.FirstOrDefault(x => x.IdSancion == idSancion && x.Activo && x.FechaFin <= ahora);
            if (s is null) return Task.FromResult(false);
            s.Activo = false;
            return Task.FromResult(true);
        }
    }

    public Task<bool> Levantar(int idSancion, int idAdministrador, DateTime ahora)
    {
        lock (datos.Sanciones)
        {
            var s = datos.Sanciones.FirstOrDefault(x => x.IdSancion == idSancion && x.Activo);
            if (s is null) return Task.FromResult(false);
            s.Activo = false;
            s.IdUsuarioLevanto = idAdministrador;
            s.FechaLevantada = ahora;
            return Task.FromResult(true);
        }
    }

    private void CompletarNavegacion(Sancion s)
    {
        s.Sancionado ??= datos.Usuarios.FirstOrDefault(u => u.IdUsuario == s.IdSancionado);
        if (s.IdSancionador is int idSanc) s.Sancionador ??= datos.Usuarios.FirstOrDefault(u => u.IdUsuario == idSanc);
        if (s.IdUsuarioLevanto is int idLev) s.UsuarioLevanto ??= datos.Usuarios.FirstOrDefault(u => u.IdUsuario == idLev);
    }
}

internal sealed class ReporteDaEnMemoria : IReporteDa
{
    public Task<List<OcupacionRecursoFila>> OcupacionPorPeriodo(DateTime? desde, DateTime? hastaExclusivo) =>
        Task.FromResult(new List<OcupacionRecursoFila>
        {
            new()
            {
                Codigo = "SALA-101", Nombre = "Sala de estudio 101", Tipo = "Sala",
                TotalReservas = 2, Completadas = 1, NoShow = 1, HorasReservadas = 3
            }
        });

    public Task<List<ReservasPorUsuarioFila>> ReservasPorUsuario(DateTime? desde, DateTime? hastaExclusivo) =>
        Task.FromResult(new List<ReservasPorUsuarioFila>());

    public Task<List<AusenciasSancionesFila>> AusenciasYSanciones(DateTime? desde, DateTime? hastaExclusivo, DateTime ahora) =>
        Task.FromResult(new List<AusenciasSancionesFila>());

    public Task<List<RecursoSolicitadoFila>> RecursosMasSolicitados(DateTime? desde, DateTime? hastaExclusivo) =>
        Task.FromResult(new List<RecursoSolicitadoFila>());
}
