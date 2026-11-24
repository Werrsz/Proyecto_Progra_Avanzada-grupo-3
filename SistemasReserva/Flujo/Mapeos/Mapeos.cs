using Abstracciones.DTOs.Bloqueo;
using Abstracciones.DTOs.Caracteristica;
using Abstracciones.DTOs.Horario;
using Abstracciones.DTOs.Recurso;
using Abstracciones.DTOs.Rol;
using Abstracciones.DTOs.Usuario;
using Abstracciones.Modelos;

namespace Flujo.Mapeos;

/// <summary>Conversión manual entre entidades y DTOs. Así la API nunca expone las entidades de EF.</summary>
public static class Mapeos
{
    public static RolRespuestaDto ADto(this Rol rol) => new(rol.IdRol, rol.Nombre);

    public static UsuarioRespuestaDto ADto(this Usuario u) =>
        new(u.IdUsuario, u.Nombre, u.Identificacion, u.Correo, u.IdRol, u.Rol?.Nombre, u.Activo);

    public static CaracteristicaRespuestaDto ADto(this Caracteristica c) => new(c.IdCaracteristica, c.Nombre);

    public static RecursoCaracteristicaRespuestaDto ADto(this RecursoCaracteristica rc) =>
        new(rc.IdCaracteristica, rc.Caracteristica?.Nombre ?? string.Empty, rc.Cantidad);

    public static HorarioRespuestaDto ADto(this HorarioRecurso h) =>
        new(h.IdHorario, h.IdRecurso, h.DiaSemana, h.HoraApertura, h.HoraCierre);

    public static BloqueoRespuestaDto ADto(this Bloqueo b) => new(b.IdBloqueo, b.IdRecurso, b.Inicio, b.Fin, b.Motivo);

    public static AprobadorRespuestaDto ADto(this RecursoAprobador ra) =>
        new(ra.IdUsuario, ra.Usuario?.Nombre ?? string.Empty, ra.Usuario?.Correo ?? string.Empty);

    public static RecursoRespuestaDto ADto(this Recurso r) => new(
        r.IdRecurso, r.Codigo, r.Nombre, r.Tipo, r.Capacidad, r.Ubicacion, r.RequiereAprobacion, r.Activo,
        r.Caracteristicas.Select(ADto).OrderBy(c => c.Nombre).ToList(),
        r.Horarios.Select(ADto).OrderBy(h => h.DiaSemana).ToList(),
        r.Bloqueos.Select(ADto).OrderBy(b => b.Inicio).ToList(),
        r.Aprobadores.Select(ADto).OrderBy(a => a.Nombre).ToList());

    public static Recurso AEntidad(this RecursoCrearDto dto) => new()
    {
        Codigo = dto.Codigo.Trim(),
        Nombre = dto.Nombre.Trim(),
        Tipo = dto.Tipo,
        Capacidad = dto.Capacidad,
        Ubicacion = dto.Ubicacion?.Trim(),
        RequiereAprobacion = dto.RequiereAprobacion,
        Activo = true,
        Aprobadores = dto.IdAprobadores.Distinct().Select(id => new RecursoAprobador { IdUsuario = id }).ToList()
    };

    public static Recurso AEntidad(this RecursoActualizarDto dto) => new()
    {
        Codigo = dto.Codigo.Trim(),
        Nombre = dto.Nombre.Trim(),
        Tipo = dto.Tipo,
        Capacidad = dto.Capacidad,
        Ubicacion = dto.Ubicacion?.Trim(),
        RequiereAprobacion = dto.RequiereAprobacion,
        Activo = dto.Activo
    };

    public static HorarioRecurso AEntidad(this HorarioGuardarDto dto, int idRecurso) => new()
    {
        IdRecurso = idRecurso,
        DiaSemana = dto.DiaSemana,
        HoraApertura = dto.HoraApertura,
        HoraCierre = dto.HoraCierre
    };

    public static Bloqueo AEntidad(this BloqueoGuardarDto dto, int idRecurso) => new()
    {
        IdRecurso = idRecurso,
        Inicio = dto.Inicio,
        Fin = dto.Fin,
        Motivo = dto.Motivo.Trim()
    };
}
