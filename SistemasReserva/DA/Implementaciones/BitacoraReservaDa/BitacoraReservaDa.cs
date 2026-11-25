using Abstracciones.Interfaces.DA.IBitacoraReservaDA;
using Abstracciones.Modelos;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Implementaciones.BitacoraReservaDa;

/// <summary>Bitácora inmutable (RG-02): esta clase solo inserta y consulta; no hay forma de editar ni borrar.</summary>
public class BitacoraReservaDa(ContextoDb contexto) : IBitacoraReservaDa
{
    public async Task<BitacoraReserva> Registrar(BitacoraReserva registro)
    {
        contexto.BitacorasReserva.Add(registro);
        await contexto.SaveChangesAsync();
        return registro;
    }

    public async Task<List<BitacoraReserva>> ListarPorReserva(int idReserva) =>
        await contexto.BitacorasReserva
            .AsNoTracking()
            .Include(b => b.Usuario)
            .Where(b => b.IdReserva == idReserva)
            .OrderBy(b => b.Fecha).ThenBy(b => b.IdBitacora)
            .ToListAsync();
}
