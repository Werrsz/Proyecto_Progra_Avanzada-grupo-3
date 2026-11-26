using Abstracciones.DTOs.Reserva;
using Abstracciones.Enums;
using Abstracciones.Interfaces.DA.IReservaConsultaDA;
using Abstracciones.Interfaces.Flujo.IReservaConsultaFlujo;
using Flujo.Mapeos;

namespace Flujo.Implementaciones.ReservaConsultaFlujo;

public class ReservaConsultaFlujo(IReservaConsultaDa consultaDa) : IReservaConsultaFlujo
{
    private const int TamanoMaximo = 50;

    public Task<PaginaDto<ReservaRespuestaDto>> ListarMias(int idUsuario, ReservaFiltroDto filtro) =>
        Listar(filtro, (pagina, tamano) => new ReservaConsulta(
            IdSolicitante: idUsuario,
            IdAprobador: null,
            ExcluirSolicitante: null,
            Estado: filtro.Estado,
            Buscar: filtro.Buscar,
            Ascendente: filtro.Orden == "fecha_asc",
            Pagina: pagina,
            Tamano: tamano));

    public Task<PaginaDto<ReservaRespuestaDto>> ListarPendientesParaAprobar(int idAprobador, ReservaFiltroDto filtro) =>
        Listar(filtro, (pagina, tamano) => new ReservaConsulta(
            IdSolicitante: null,
            IdAprobador: idAprobador,
            ExcluirSolicitante: idAprobador,
            Estado: EstadoReserva.Pendiente,
            Buscar: filtro.Buscar,
            Ascendente: true,
            Pagina: pagina,
            Tamano: tamano));

    private async Task<PaginaDto<ReservaRespuestaDto>> Listar(
        ReservaFiltroDto filtro, Func<int, int, ReservaConsulta> crearConsulta)
    {
        var pagina = Math.Max(1, filtro.Pagina);
        var tamano = Math.Clamp(filtro.Tamano, 1, TamanoMaximo);

        var (reservas, total) = await consultaDa.Listar(crearConsulta(pagina, tamano));

        return new PaginaDto<ReservaRespuestaDto>(reservas.Select(r => r.ADto()).ToList(), total, pagina, tamano);
    }
}