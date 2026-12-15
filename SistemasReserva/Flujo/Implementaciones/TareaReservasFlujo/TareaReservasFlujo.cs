using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IBitacoraReservaDA;
using Abstracciones.Interfaces.DA.IReservaDA;
using Abstracciones.Interfaces.DA.IReservaSeguimientoDA;
using Abstracciones.Interfaces.DA.ITransaccionDA;
using Abstracciones.Interfaces.Flujo.ITareaReservasFlujo;
using Abstracciones.Interfaces.Flujo.IValidadores;
using Abstracciones.Modelos;
using Abstracciones.Opciones;

namespace Flujo.Implementaciones.TareaReservasFlujo;

/// <summary>
/// Reglas por tiempo: RN-05 (NoShow) y RN-08 (expirar pendientes). Los cambios los hace el "Sistema":
/// en la bitácora el usuario queda en nulo y se muestra como "Sistema". Flujo no conoce el BackgroundService
/// que lo invoca (vive en el API), así que estas reglas se prueban como cualquier otra.
/// </summary>
public class TareaReservasFlujo(
    IReservaSeguimientoDa seguimientoDa,
    IReservaDa reservaDa,
    IBitacoraReservaDa bitacoraDa,
    ITransaccionDa transaccion,
    IValidadorTransicionEstado validadorTransicion,
    RecepcionOpciones opciones,
    TimeProvider reloj) : ITareaReservasFlujo
{
    /// <summary>Comentario exacto que pide RN-08.</summary>
    public const string ComentarioExpirada = "Expirada sin resolver";

    public Task<List<int>> ObtenerReservasSinEntrega() =>
        seguimientoDa.ListarAprobadasConInicioAnteriorA(LimiteDeEntrega(reloj.GetLocalNow().DateTime));

    public Task<List<int>> ObtenerPendientesVencidas() =>
        seguimientoDa.ListarPendientesConInicioHasta(reloj.GetLocalNow().DateTime);

    public Task<bool> MarcarNoShow(int idReserva) =>
        CambiarComoSistema(
            idReserva,
            esperado: EstadoReserva.Aprobada,
            nuevo: EstadoReserva.NoShow,
            estaVencida: (reserva, ahora) => ahora > reserva.FechaInicio.AddMinutes(opciones.MinutosTolerancia),
            comentario: $"No se registró la entrega dentro de los {opciones.MinutosTolerancia} minutos posteriores al inicio");

    public Task<bool> ExpirarPendiente(int idReserva) =>
        CambiarComoSistema(
            idReserva,
            esperado: EstadoReserva.Pendiente,
            nuevo: EstadoReserva.Cancelada,
            estaVencida: (reserva, ahora) => ahora >= reserva.FechaInicio,
            comentario: ComentarioExpirada);

    /// <summary>
    /// Cambia el estado solo si la reserva sigue en el estado esperado y ya venció. Es idempotente: si la tarea corre dos
    /// veces, o la reserva cambió mientras tanto (se entregó, se aprobó, se canceló), no hace nada y no duplica la bitácora.
    /// Devuelve true solo si realizó el cambio.
    /// </summary>
    private async Task<bool> CambiarComoSistema(
        int idReserva,
        EstadoReserva esperado,
        EstadoReserva nuevo,
        Func<Reserva, DateTime, bool> estaVencida,
        string comentario)
    {
        var reserva = await reservaDa.ObtenerReserva(idReserva);
        var ahora = reloj.GetLocalNow().DateTime;

        if (reserva is null || reserva.Estado != esperado || !estaVencida(reserva, ahora))
            return false;

        validadorTransicion.Validar(reserva.Estado, nuevo); // RG-01

        try
        {
            return await transaccion.Ejecutar(async () =>
            {
                // Control de concurrencia (RowVersion): si alguien cambió la reserva después de leerla, lanza ConflictoException.
                if (await reservaDa.ActualizarEstado(idReserva, nuevo, reserva.Version) is null)
                    return false;

                await bitacoraDa.Registrar(new BitacoraReserva
                {
                    IdReserva = idReserva,
                    IdUsuario = null, // nulo = "Sistema"
                    EstadoAnterior = reserva.Estado,
                    EstadoNuevo = nuevo,
                    Comentario = comentario,
                    Fecha = reloj.GetUtcNow().UtcDateTime
                });

                return true;
            });
        }
        catch (ConflictoException)
        {
            // Otro proceso ganó la carrera: la reserva ya no está como la leímos. Nada que hacer.
            return false;
        }
    }

    /// <summary>La entrega vence "tolerancia" minutos después del inicio: son NoShow las reservas con inicio anterior a este límite.</summary>
    private DateTime LimiteDeEntrega(DateTime ahora) => ahora.AddMinutes(-opciones.MinutosTolerancia);
}
