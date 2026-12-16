using Abstracciones.Enums;
using Abstracciones.Modelos;
using DA.Contexto;
using Microsoft.EntityFrameworkCore;

namespace DA.Configuraciones;

/// <summary>
/// Siembra al menos 30 reservas de ejemplo en distintos estados (Completada, NoShow, Aprobada, Pendiente, Cancelada, Rechazada)
/// para demostrar el sistema (Sec. 6.7) y alimentar el modelo de predicción de NoShow con ML.NET (HU-18).
/// </summary>
public static class SemillaReservas
{
    public static async Task AsegurarReservasSemillaAsync(ContextoDb contexto)
    {
        if (!contexto.Database.IsRelational()) return;
        if (await contexto.Reservas.CountAsync() >= 30) return;

        var hoy = DateTime.Today;
        var basePasado = hoy.AddDays(-25);

        var lote = new List<Reserva>
        {
            // Historial Completada (anticipación normal: 2-5 días antes, usuarios 1, 2, 3)
            Crear(1, 3, basePasado.AddDays(1).AddHours(9), 2, 4, "Estudio grupal cálculo", EstadoReserva.Completada, 72),
            Crear(2, 3, basePasado.AddDays(2).AddHours(10), 2, 6, "Reunión proyecto web", EstadoReserva.Completada, 48),
            Crear(4, 3, basePasado.AddDays(3).AddHours(14), 2, 15, "Práctica bases de datos", EstadoReserva.Completada, 96),
            Crear(5, 1, basePasado.AddDays(4).AddHours(8), 2, 12, "Sesión laboratorio química", EstadoReserva.Completada, 72),
            Crear(6, 3, basePasado.AddDays(5).AddHours(13), 3, 1, "Exposición curso redes", EstadoReserva.Completada, 48),
            Crear(1, 2, basePasado.AddDays(6).AddHours(11), 2, 5, "Tutoría programación", EstadoReserva.Completada, 60),
            Crear(2, 1, basePasado.AddDays(7).AddHours(15), 2, 8, "Revisión de avance", EstadoReserva.Completada, 48),
            Crear(3, 2, basePasado.AddDays(8).AddHours(14), 2, 40, "Charla de ingeniería", EstadoReserva.Completada, 120),
            Crear(4, 1, basePasado.AddDays(9).AddHours(9), 2, 20, "Taller Entity Framework", EstadoReserva.Completada, 72),
            Crear(8, 3, basePasado.AddDays(10).AddHours(16), 2, 1, "Evento estudiantil", EstadoReserva.Completada, 48),
            Crear(1, 3, basePasado.AddDays(11).AddHours(10), 2, 4, "Repaso examen parcial", EstadoReserva.Completada, 36),
            Crear(2, 3, basePasado.AddDays(12).AddHours(13), 2, 7, "Preparación defensa", EstadoReserva.Completada, 72),
            Crear(5, 2, basePasado.AddDays(13).AddHours(9), 2, 10, "Práctica guiada", EstadoReserva.Completada, 48),
            Crear(6, 1, basePasado.AddDays(14).AddHours(15), 2, 1, "Presentación departamental", EstadoReserva.Completada, 96),

            // Historial NoShow (poca anticipación: 1-6 horas antes, para que ML.NET aprenda el patrón)
            Crear(1, 3, basePasado.AddDays(2).AddHours(16), 1, 3, "Reserva de último minuto", EstadoReserva.NoShow, 2),
            Crear(2, 3, basePasado.AddDays(4).AddHours(17), 1, 5, "Reunión rápida", EstadoReserva.NoShow, 3),
            Crear(6, 3, basePasado.AddDays(6).AddHours(14), 2, 1, "Préstamo rápido proyector", EstadoReserva.NoShow, 1),
            Crear(4, 3, basePasado.AddDays(8).AddHours(16), 2, 10, "Práctica libre", EstadoReserva.NoShow, 4),
            Crear(1, 2, basePasado.AddDays(10).AddHours(17), 1, 4, "Sesión breve", EstadoReserva.NoShow, 2),
            Crear(7, 3, basePasado.AddDays(12).AddHours(15), 2, 1, "Grabación corta", EstadoReserva.NoShow, 5),
            Crear(8, 2, basePasado.AddDays(14).AddHours(16), 2, 1, "Prueba de audio", EstadoReserva.NoShow, 3),
            Crear(2, 3, basePasado.AddDays(15).AddHours(15), 2, 6, "Grupo de lectura", EstadoReserva.NoShow, 4),

            // Canceladas y Rechazadas
            Crear(3, 3, basePasado.AddDays(16).AddHours(10), 2, 80, "Asamblea general", EstadoReserva.Cancelada, 48),
            Crear(4, 2, basePasado.AddDays(17).AddHours(11), 2, 25, "Simulacro de red", EstadoReserva.Cancelada, 30),
            Crear(3, 3, basePasado.AddDays(18).AddHours(14), 2, 90, "Torneo videojuegos", EstadoReserva.Rechazada, 24),
            Crear(7, 3, basePasado.AddDays(19).AddHours(10), 2, 1, "Grabación externa", EstadoReserva.Rechazada, 12),

            // Futuras Aprobadas y Pendientes (visibles en Mis reservas, Aprobaciones y Calendario)
            Crear(1, 3, hoy.AddDays(1).AddHours(9), 2, 5, "Reunión de estudio", EstadoReserva.Aprobada, 48),
            Crear(2, 3, hoy.AddDays(2).AddHours(14), 2, 8, "Taller de arquitectura", EstadoReserva.Aprobada, 72),
            Crear(5, 1, hoy.AddDays(3).AddHours(10), 2, 14, "Práctica de laboratorio", EstadoReserva.Aprobada, 48),
            Crear(6, 2, hoy.AddDays(4).AddHours(13), 2, 1, "Charla de capacitación", EstadoReserva.Aprobada, 72),
            Crear(3, 3, hoy.AddDays(2).AddHours(16), 2, 50, "Seminario de software", EstadoReserva.Pendiente, 24),
            Crear(4, 3, hoy.AddDays(3).AddHours(14), 2, 22, "Laboratorio de pruebas", EstadoReserva.Pendiente, 18),
            Crear(7, 3, hoy.AddDays(4).AddHours(10), 2, 1, "Video demostrativo", EstadoReserva.Pendiente, 3),
            Crear(3, 1, hoy.AddDays(5).AddHours(15), 2, 70, "Defensa final SC-701", EstadoReserva.Pendiente, 48)
        };

        contexto.Reservas.AddRange(lote);
        await contexto.SaveChangesAsync();

        foreach (var r in lote)
        {
            contexto.BitacorasReserva.Add(new BitacoraReserva
            {
                IdReserva = r.IdReserva,
                IdUsuario = r.IdUsuarioSolicita,
                EstadoAnterior = null,
                EstadoNuevo = r.Estado,
                Comentario = "Reserva sembrada para demostración",
                Fecha = r.FechaCreacion
            });
        }
        await contexto.SaveChangesAsync();
    }

    private static Reserva Crear(int idRecurso, int idUsuario, DateTime inicio, int horas, int asistentes, string motivo, EstadoReserva estado, int horasAnticipacion) =>
        new()
        {
            IdRecurso = idRecurso,
            IdUsuarioSolicita = idUsuario,
            FechaInicio = inicio,
            FechaFin = inicio.AddHours(horas),
            Asistentes = asistentes,
            Motivo = motivo,
            Estado = estado,
            FechaCreacion = inicio.AddHours(-horasAnticipacion)
        };
}
