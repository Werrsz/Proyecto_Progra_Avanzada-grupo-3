using Abstracciones.Excepciones;
using Abstracciones.Interfaces.DA.IReservaSeguimientoDA;
using Abstracciones.Interfaces.Flujo.IValidadores;

namespace Flujo.Implementaciones.Validadores;

/// <summary>
/// RN-09: desactivar un recurso con reservas activas futuras exige la confirmación explícita del administrador.
/// Las reservas existentes no se tocan (se mantienen); la regla "un recurso inactivo no admite reservas nuevas"
/// ya la aplica ValidadorDisponibilidadRecurso al crear la reserva.
/// </summary>
public class ValidadorDesactivacionRecurso(IReservaSeguimientoDa seguimientoDa, TimeProvider reloj)
    : IValidadorDesactivacionRecurso
{
    public const string CodigoRegla = "RN-09";

    public async Task Validar(int idRecurso, bool confirmado)
    {
        var afectadas = await seguimientoDa.ContarActivasFuturasDeRecurso(idRecurso, reloj.GetLocalNow().DateTime);

        if (afectadas == 0 || confirmado) return;

        var texto = afectadas == 1 ? "1 reserva activa futura" : $"{afectadas} reservas activas futuras";
        throw new ConfirmacionRequeridaException(
            $"El recurso tiene {texto}. Las reservas se mantienen, pero el recurso dejará de aceptar reservas nuevas. " +
            "Confirme la desactivación para continuar.",
            afectadas);
    }
}
