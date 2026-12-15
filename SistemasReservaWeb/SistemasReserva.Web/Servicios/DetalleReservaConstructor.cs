using SistemasReserva.Web.Models.Api;
using SistemasReserva.Web.ViewModels;

namespace SistemasReserva.Web.Servicios;

/// <summary>
/// Arma el detalle de una reserva con su historial y su registro de uso (solo para el administrador, HU-16).
/// Si el historial falla no se rompe la página: se muestra el motivo en su lugar.
/// </summary>
public static class DetalleReservaConstructor
{
    public static async Task<ReservaDetalleViewModel> Armar(IApiHistorialCliente historial, ReservaApi reserva)
    {
        HistorialReservaApi? bitacora = null;
        string? error = null;
        try
        {
            bitacora = await historial.ObtenerHistorial(reserva.IdReserva);
        }
        catch (ApiException ex)
        {
            error = ex.Message;
        }

        RegistroUsoApi? uso = null;
        try
        {
            uso = await historial.ObtenerUso(reserva.IdReserva);
        }
        catch (ApiException)
        {
            // Sin registro de uso: la reserva todavía no se entregó. No es un error.
        }

        return new ReservaDetalleViewModel { Reserva = reserva, Historial = bitacora, Uso = uso, ErrorHistorial = error };
    }
}
