using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.DA.ICaracteristicaDA;

public interface ICaracteristicaDa
{
    Task<List<Caracteristica>> ListarTodas();
    Task<Caracteristica?> ObtenerCaracteristica(int idCaracteristica);
    Task<bool> ExisteNombre(string nombre, int? excluirIdCaracteristica = null);
    Task<bool> EstaEnUso(int idCaracteristica);
    Task<Caracteristica> CrearCaracteristica(Caracteristica caracteristica);
    Task<Caracteristica?> ModificarCaracteristica(int idCaracteristica, Caracteristica caracteristica);
    Task<bool> EliminarCaracteristica(int idCaracteristica);
}
