using System.ComponentModel.DataAnnotations;

namespace Abstracciones.Opciones;

/// <summary>Configuración de la tarea en segundo plano de reservas (RN-05 y RN-08). Sección "TareaReservas" de appsettings.</summary>
public class TareaReservasOpciones
{
    public const string Seccion = "TareaReservas";

    /// <summary>Permite apagar la tarea (por ejemplo, en las pruebas de integración o al correr varias instancias del API).</summary>
    public bool Habilitada { get; set; } = true;

    /// <summary>Cada cuántos segundos se revisan las reservas vencidas.</summary>
    [Range(1, 3600)]
    public int IntervaloSegundos { get; set; } = 60;
}
