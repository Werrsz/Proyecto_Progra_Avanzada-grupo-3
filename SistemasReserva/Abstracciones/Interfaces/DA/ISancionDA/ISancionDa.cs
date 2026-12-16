using Abstracciones.Enums;
using Abstracciones.Modelos;

namespace Abstracciones.Interfaces.DA.ISancionDA;

/// <param name="Ahora">Hora (UTC) con la que se decide si una sanción sigue activa o ya venció.</param>
public record SancionConsulta(EstadoSancion? Estado, DateTime Ahora, int Pagina, int Tamano);

/// <summary>Una sanción nunca se borra: solo se crea, se consulta y cambia su estado (vence o se levanta).</summary>
public interface ISancionDa
{
    Task<Sancion> Crear(Sancion sancion);

    /// <summary>La sanción con el sancionado, el sancionador y quien la levantó incluidos, o null si no existe.</summary>
    Task<Sancion?> Obtener(int idSancion);

    /// <summary>Sanción activa del usuario que todavía no llega a su fecha de fin (la que bloquea reservas, RN-06), o null.</summary>
    Task<Sancion?> ObtenerActiva(int idUsuario, DateTime ahora);

    /// <summary>Última sanción automática del usuario, activa o no (sirve para no contar dos veces las mismas ausencias).</summary>
    Task<Sancion?> ObtenerUltimaAutomatica(int idUsuario);

    /// <summary>Verdadero si el registro de uso ya originó una sanción (una por devolución).</summary>
    Task<bool> ExistePorRegistro(int idRegistro);

    Task<(List<Sancion> Elementos, int Total)> Listar(SancionConsulta consulta);

    /// <summary>Cuenta las reservas NoShow del usuario cuyo inicio es igual o posterior a la fecha indicada (hora local, como FechaInicio de la reserva).</summary>
    Task<int> ContarAusencias(int idUsuario, DateTime desde);

    /// <summary>Ids de usuarios con al menos "minimo" ausencias desde la fecha indicada (hora local) y sin una sanción activa vigente a "ahora" (UTC).</summary>
    Task<List<int>> ListarUsuariosConAusencias(DateTime desde, int minimo, DateTime ahora);

    /// <summary>Ids de sanciones que siguen marcadas como activas pero ya llegaron a su fecha de fin.</summary>
    Task<List<int>> ListarVencidas(DateTime ahora);

    /// <summary>Marca como inactiva una sanción vencida. Devuelve false si ya no estaba activa o aún no vence (idempotente).</summary>
    Task<bool> Vencer(int idSancion, DateTime ahora);

    /// <summary>Levanta la sanción activa guardando quién y cuándo. Devuelve false si ya no estaba activa.</summary>
    Task<bool> Levantar(int idSancion, int idAdministrador, DateTime ahora);
}
