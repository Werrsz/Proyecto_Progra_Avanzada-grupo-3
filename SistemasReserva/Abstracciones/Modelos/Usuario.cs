namespace Abstracciones.Modelos;

public class Usuario
{
    public int IdUsuario { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Identificacion { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public int IdRol { get; set; }

    // Anulable a propósito: al crear/editar solo se envía IdRol; EF carga el Rol cuando se pide con Include.
    public Rol? Rol { get; set; }
    public bool Activo { get; set; } = true;
}
