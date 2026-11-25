using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IReservaDA;
using Abstracciones.Interfaces.Flujo.IValidadores;

namespace Flujo.Implementaciones.Validadores;

/// <summary>
/// RN-01: no se puede reservar un recurso si existe otra reserva Aprobada o EnUso que se solape.
/// Las reservas Pendientes no bloquean el horario (solo cuentan las ya aprobadas o en uso).
/// </summary>
public class ValidadorSolapamientoReserva(IReservaDa reservaDa) : IValidadorSolapamientoReserva
{
    public const string CodigoRegla = "RN-01";

    public async Task Validar(int idRecurso, DateTime inicio, DateTime fin, int? excluirIdReserva = null)
    {
        // Toda reserva empieza y termina el mismo día (lo exige RN-02), así que basta con revisar las de ese día.
        var bloqueantes = await reservaDa.ListarBloqueantesDelDia(idRecurso, inicio.Date);

        var choque = bloqueantes.FirstOrDefault(r =>
            r.IdReserva != excluirIdReserva && Solapa(inicio, fin, r.FechaInicio, r.FechaFin));

        if (choque is not null)
            throw new ReservaSolapadaException(
                $"{CodigoRegla}: el recurso ya tiene una reserva de {choque.FechaInicio:HH:mm} a {choque.FechaFin:HH:mm} que se solapa con ese horario.");
    }

    /// <summary>Terminar y empezar a la misma hora no es solapamiento, por eso las comparaciones son estrictas.</summary>
    public static bool Solapa(DateTime inicioA, DateTime finA, DateTime inicioB, DateTime finB) =>
        inicioA < finB && finA > inicioB;
}
