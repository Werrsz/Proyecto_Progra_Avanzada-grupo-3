using Abstracciones.DTOs.Autenticacion;

namespace Abstracciones.Interfaces.Flujo.IAutenticacionFlujo;

public interface IAutenticacionFlujo
{
    Task<SesionDto> IniciarSesion(LoginDto login);
}
