using Abstracciones.DTOs.Reserva;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IAprobacionDA;
using Abstracciones.Interfaces.DA.IBitacoraReservaDA;
using Abstracciones.Interfaces.DA.IReservaDA;
using Abstracciones.Interfaces.Flujo.IHistorialReservaFlujo;
using Flujo.Mapeos;

namespace Flujo.Implementaciones.HistorialReservaFlujo;

/// <summary>
/// HU-16 y sección 6.2: reúne la bitácora de estados y las decisiones de aprobación de una reserva. Solo consulta:
/// la bitácora no se puede editar ni borrar desde el sistema.
/// </summary>
public class HistorialReservaFlujo(
    IReservaDa reservaDa,
    IBitacoraReservaDa bitacoraDa,
    IAprobacionDa aprobacionDa) : IHistorialReservaFlujo
{
    public async Task<HistorialReservaDto> ObtenerHistorial(int idReserva)
    {
        if (await reservaDa.ObtenerReserva(idReserva) is null)
            throw new NoEncontradoException($"No existe la reserva {idReserva}.");

        var bitacora = (await bitacoraDa.ListarPorReserva(idReserva)).Select(b => b.ADto()).ToList();
        var aprobaciones = (await aprobacionDa.ListarPorReserva(idReserva)).Select(a => a.ADto()).ToList();

        return new HistorialReservaDto(idReserva, bitacora, aprobaciones);
    }
}
