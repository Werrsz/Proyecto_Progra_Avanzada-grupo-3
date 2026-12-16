namespace Abstracciones.Interfaces.Flujo.IValidadores;

/// <summary>RN-06: un usuario con una sanción activa no puede crear reservas (403).</summary>
public interface IValidadorSancionActiva
{
    Task Validar(int idUsuario);
}
