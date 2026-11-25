using System.ComponentModel.DataAnnotations;
using Abstracciones.Enums;
using Abstracciones.Validaciones;

namespace Abstracciones.DTOs.Reserva;

/// <summary>Datos para crear una reserva. El usuario que reserva sale del token, nunca del cuerpo (evita el over-posting).</summary>
[FinPosteriorAInicio(nameof(Inicio), nameof(Fin), ErrorMessage = "La hora de fin debe ser posterior a la de inicio.")]
public class ReservaCrearDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un recurso.")]
    public int IdRecurso { get; set; }

    public DateTime Inicio { get; set; }

    public DateTime Fin { get; set; }

    [Range(1, 10000, ErrorMessage = "Indique al menos un asistente.")]
    public int Asistentes { get; set; }

    [MaxLength(500)]
    public string? Motivo { get; set; }
}

/// <summary>Version viaja en Base64; el cliente la devuelve al cambiar el estado para detectar conflictos de concurrencia.</summary>
public record ReservaRespuestaDto(
    int IdReserva,
    int IdRecurso,
    string RecursoCodigo,
    string RecursoNombre,
    int IdUsuarioSolicita,
    string UsuarioNombre,
    DateTime Inicio,
    DateTime Fin,
    int Asistentes,
    string? Motivo,
    EstadoReserva Estado,
    DateTime FechaCreacion,
    string Version);

public record BitacoraRespuestaDto(
    int IdBitacora,
    int IdReserva,
    int? IdUsuario,
    string Usuario,
    EstadoReserva? EstadoAnterior,
    EstadoReserva EstadoNuevo,
    string? Comentario,
    DateTime Fecha);
