namespace Abstracciones.DTOs.Autenticacion;

/// <summary>Respuesta del login: el token y los datos que la interfaz necesita para armar el menú.</summary>
public record SesionDto(string Token, DateTime ExpiraUtc, int IdUsuario, string Nombre, string Correo, string Rol);
