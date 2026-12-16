namespace Abstracciones.DTOs.Reserva;

/// <summary>Predicción informativa de riesgo de ausencia (NoShow) con ML.NET (HU-18).</summary>
public record RiesgoNoShowDto(
    int IdReserva,
    int? Porcentaje,
    string Etiqueta,
    bool TieneDatosSuficientes);
