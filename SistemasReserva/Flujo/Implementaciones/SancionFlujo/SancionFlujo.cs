using Abstracciones.DTOs.Reserva;
using Abstracciones.DTOs.Sancion;
using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IRegistroUsoDA;
using Abstracciones.Interfaces.DA.ISancionDA;
using Abstracciones.Interfaces.Flujo.ISancionFlujo;
using Abstracciones.Modelos;
using Flujo.Mapeos;

namespace Flujo.Implementaciones.SancionFlujo;

/// <summary>
/// Sanciones manuales del administrador (RN-07, HU-15). Las automáticas las crea TareaSancionesFlujo.
/// La sanción guarda por sí misma quién la creó y quién la levantó (y cuándo): ese es su registro de auditoría.
/// </summary>
public class SancionFlujo(
    ISancionDa sancionDa,
    IRegistroUsoDa registroDa,
    TimeProvider reloj) : ISancionFlujo
{
    public const string CodigoRegla = "RN-07";

    private const int TamanoMaximo = 50;

    public async Task<SancionRespuestaDto> CrearManual(int idAdministrador, SancionCrearDto dto)
    {
        var motivo = dto.Motivo?.Trim();
        if (string.IsNullOrWhiteSpace(motivo))
            throw new ReglaNegocioException(CodigoRegla, "El motivo de la sanción es obligatorio.");
        if (dto.DuracionDias < 1)
            throw new ReglaNegocioException(CodigoRegla, "La duración de la sanción debe ser de al menos 1 día.");

        var registro = await registroDa.ObtenerPorId(dto.IdRegistro)
                       ?? throw new NoEncontradoException($"No existe el registro de uso {dto.IdRegistro}.");

        // RN-07: solo una devolución Dañada o Incompleta puede generar una sanción manual.
        if (!registro.RequiereRevision)
            throw new ReglaNegocioException(CodigoRegla,
                "Solo una devolución Dañada o Incompleta puede generar una sanción manual.");

        if (await sancionDa.ExistePorRegistro(registro.IdRegistro))
            throw new ConflictoException($"El registro de uso {registro.IdRegistro} ya tiene una sanción.");

        var idSancionado = registro.Reserva?.IdUsuarioSolicita
                           ?? throw new NoEncontradoException($"El registro de uso {dto.IdRegistro} no tiene una reserva asociada.");

        var ahora = reloj.GetUtcNow().UtcDateTime;
        var creada = await sancionDa.Crear(new Sancion
        {
            IdSancionado = idSancionado,
            IdSancionador = idAdministrador,
            IdRegistro = registro.IdRegistro,
            Tipo = TipoSancion.Manual,
            Motivo = motivo,
            FechaInicio = ahora,
            FechaFin = ahora.AddDays(dto.DuracionDias),
            Activo = true
        });

        return await Obtener(creada.IdSancion);
    }

    public async Task<SancionRespuestaDto> Levantar(int idAdministrador, int idSancion)
    {
        var ahora = reloj.GetUtcNow().UtcDateTime;
        _ = await sancionDa.Obtener(idSancion) ?? throw NoEncontrada(idSancion);

        // El DA solo la levanta si sigue activa y vigente: dos administradores a la vez no la levantan dos veces.
        if (!await sancionDa.Levantar(idSancion, idAdministrador, ahora))
            throw new ConflictoException("La sanción ya no está activa: venció o ya fue levantada.");

        return await Obtener(idSancion);
    }

    public async Task<SancionRespuestaDto> Obtener(int idSancion)
    {
        var sancion = await sancionDa.Obtener(idSancion) ?? throw NoEncontrada(idSancion);
        return sancion.ADto(reloj.GetUtcNow().UtcDateTime);
    }

    public async Task<PaginaDto<SancionRespuestaDto>> Listar(SancionFiltroDto filtro)
    {
        var pagina = Math.Max(1, filtro.Pagina);
        var tamano = Math.Clamp(filtro.Tamano, 1, TamanoMaximo);
        var ahora = reloj.GetUtcNow().UtcDateTime;

        var (sanciones, total) = await sancionDa.Listar(new SancionConsulta(filtro.Estado, ahora, pagina, tamano));

        return new PaginaDto<SancionRespuestaDto>(sanciones.Select(s => s.ADto(ahora)).ToList(), total, pagina, tamano);
    }

    public async Task<List<RegistroRevisionRespuestaDto>> ListarRegistrosParaRevision() =>
        (await registroDa.ListarParaRevision()).Select(r => r.ARevisionDto()).ToList();

    private static NoEncontradoException NoEncontrada(int idSancion) => new($"No existe la sanción {idSancion}.");
}
