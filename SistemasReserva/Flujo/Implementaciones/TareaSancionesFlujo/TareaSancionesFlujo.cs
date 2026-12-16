using Abstracciones.Enums;
using Abstracciones.Interfaces.DA.ISancionDA;
using Abstracciones.Interfaces.Flujo.ITareaSancionesFlujo;
using Abstracciones.Modelos;
using Abstracciones.Opciones;

namespace Flujo.Implementaciones.TareaSancionesFlujo;

/// <summary>
/// Sanciones por tiempo: creación automática tras N ausencias en D días (RN-06, HU-14) y vencimiento al llegar FechaFin.
/// N, D y X salen de la configuración (RG-03). Quien crea y vence las sanciones es el "Sistema": IdSancionador queda nulo.
/// </summary>
public class TareaSancionesFlujo(
    ISancionDa sancionDa,
    SancionesOpciones opciones,
    TimeProvider reloj) : ITareaSancionesFlujo
{
    public Task<List<int>> ObtenerUsuariosConAusencias() =>
        sancionDa.ListarUsuariosConAusencias(
            reloj.GetLocalNow().DateTime.AddDays(-opciones.VentanaDias),
            opciones.AusenciasParaSancion,
            reloj.GetUtcNow().UtcDateTime);

    public async Task<bool> CrearSancionAutomatica(int idUsuario)
    {
        var ahora = reloj.GetUtcNow().UtcDateTime;

        // HU-14.5: no se crea otra sanción si el usuario ya tiene una activa (también cubre que la tarea corra dos veces).
        if (await sancionDa.ObtenerActiva(idUsuario, ahora) is not null)
            return false;

        // Solo cuentan las ausencias posteriores a la última sanción automática: sin esto, al vencer la sanción el mismo usuario
        // quedaría sancionado de nuevo por las ausencias que ya pagó mientras sigan dentro de la ventana de D días.
        // Las ausencias (inicio de la reserva) están en hora local y las sanciones en UTC: se comparan en la misma hora.
        var desde = reloj.GetLocalNow().DateTime.AddDays(-opciones.VentanaDias);
        var ultima = await sancionDa.ObtenerUltimaAutomatica(idUsuario);
        if (ultima is not null)
        {
            var inicioLocal = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(ultima.FechaInicio, DateTimeKind.Utc), reloj.LocalTimeZone);
            if (inicioLocal > desde) desde = inicioLocal;
        }

        var ausencias = await sancionDa.ContarAusencias(idUsuario, desde);
        if (ausencias < opciones.AusenciasParaSancion)
            return false;

        await sancionDa.Crear(new Sancion
        {
            IdSancionado = idUsuario,
            IdSancionador = null, // nulo = "Sistema"
            IdRegistro = null,
            Tipo = TipoSancion.Automatica,
            Motivo = $"{ausencias} ausencias en {opciones.VentanaDias} días",
            FechaInicio = ahora,
            FechaFin = ahora.AddDays(opciones.DiasSancion),
            Activo = true
        });

        return true;
    }

    public Task<List<int>> ObtenerSancionesVencidas() => sancionDa.ListarVencidas(reloj.GetUtcNow().UtcDateTime);

    public Task<bool> VencerSancion(int idSancion) => sancionDa.Vencer(idSancion, reloj.GetUtcNow().UtcDateTime);
}
