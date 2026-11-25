using Abstracciones.Enums;
using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IReservaDA;
using Abstracciones.Modelos;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Implementaciones.ReservaDa;

public class ReservaDa(ContextoDb contexto) : IReservaDa
{
    public async Task<Reserva?> ObtenerReserva(int idReserva) =>
        await contexto.Reservas
            .AsNoTracking()
            .Include(r => r.Recurso)
            .Include(r => r.Usuario)
            .FirstOrDefaultAsync(r => r.IdReserva == idReserva);

    public async Task<Reserva> CrearReserva(Reserva reserva)
    {
        contexto.Reservas.Add(reserva);
        await contexto.SaveChangesAsync();
        return reserva;
    }

    public async Task BloquearRecurso(int idRecurso)
    {
        if (contexto.Database.CurrentTransaction is null)
            throw new InvalidOperationException("BloquearRecurso debe ejecutarse dentro de ITransaccionDa.Ejecutar.");

        // UPDLOCK mantiene el candado sobre la fila del recurso hasta que termine la transacción:
        // otra reserva del mismo recurso espera aquí y, cuando continúa, ya ve la reserva recién guardada.
        _ = await contexto.Database
            .SqlQuery<int>($"SELECT IdRecurso AS Value FROM Recursos WITH (UPDLOCK, ROWLOCK) WHERE IdRecurso = {idRecurso}")
            .ToListAsync();
    }

    public async Task<List<Reserva>> ListarBloqueantesDelDia(int idRecurso, DateTime dia)
    {
        var desde = dia.Date;
        var hasta = desde.AddDays(1);

        return await contexto.Reservas
            .AsNoTracking()
            .Where(r => r.IdRecurso == idRecurso
                        && r.FechaInicio >= desde && r.FechaInicio < hasta
                        && (r.Estado == EstadoReserva.Aprobada || r.Estado == EstadoReserva.EnUso))
            .OrderBy(r => r.FechaInicio)
            .ToListAsync();
    }

    public async Task<int> ContarActivas(int idUsuario, DateTime desde, DateTime hasta) =>
        await contexto.Reservas
            .AsNoTracking()
            .CountAsync(r => r.IdUsuarioSolicita == idUsuario
                             && r.FechaInicio >= desde && r.FechaInicio < hasta
                             && (r.Estado == EstadoReserva.Pendiente
                                 || r.Estado == EstadoReserva.Aprobada
                                 || r.Estado == EstadoReserva.EnUso));

    public async Task<Reserva?> ActualizarEstado(int idReserva, EstadoReserva nuevoEstado, byte[]? versionEsperada)
    {
        var existente = await contexto.Reservas.FirstOrDefaultAsync(r => r.IdReserva == idReserva);
        if (existente is null) return null;

        // Se compara contra la versión que el cliente vio, no contra la que se acaba de leer.
        if (versionEsperada is not null)
            contexto.Entry(existente).Property(r => r.Version).OriginalValue = versionEsperada;

        existente.Estado = nuevoEstado;

        try
        {
            await contexto.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictoException("La reserva fue modificada por otro usuario. Recargue la página e intente de nuevo.");
        }

        return existente;
    }
}
