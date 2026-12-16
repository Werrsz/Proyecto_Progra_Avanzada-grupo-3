using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.ISancionDA;
using Abstracciones.Interfaces.Flujo.IValidadores;
using Flujo.Mapeos;

namespace Flujo.Implementaciones.Validadores;

/// <summary>
/// RN-06: un usuario con una sanción activa no puede crear reservas (403). La consulta exige que la sanción no haya llegado
/// a su fecha de fin, así que el bloqueo termina a tiempo aunque la tarea que las vence todavía no haya corrido.
/// </summary>
public class ValidadorSancionActiva(ISancionDa sancionDa, TimeProvider reloj) : IValidadorSancionActiva
{
    public const string CodigoRegla = "RN-06";

    public async Task Validar(int idUsuario)
    {
        var activa = await sancionDa.ObtenerActiva(idUsuario, reloj.GetUtcNow().UtcDateTime);
        if (activa is null) return;

        // La fecha se guarda en UTC; en el mensaje se muestra la hora local del servidor para el usuario.
        var fin = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(activa.FechaFin, DateTimeKind.Utc), reloj.LocalTimeZone);
        throw new AccesoDenegadoException(
            $"No puede reservar: tiene una sanción activa hasta el {Formatos.FechaHora(fin)}. Motivo: {activa.Motivo}");
    }
}
