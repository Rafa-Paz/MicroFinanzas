using Microfinanzas.API.Dtos.Comun;
using Microfinanzas.API.Dtos.Transacciones;

namespace Microfinanzas.API.Servicios.Transacciones
{
    public interface ITransaccionService
    {
        Task<RespuestaDto<PaginaDto<TransaccionDto>>> ObtenerPaginaAsync(
            int pagina = 1,
            int? tamanoPagina = null,
            string? terminoBusqueda = null,
            Guid? usuarioId = null,
            Guid? categoriaId = null,
            string? tipo = null,
            DateTime? fechaDesde = null,
            DateTime? fechaHasta = null);

        Task<RespuestaDto<TransaccionDetalleDto>> ObtenerUnoAsync(Guid id);
        Task<RespuestaDto<TransaccionRespuestaAccionDto>> CrearAsync(CrearTransaccionDto dto);
        Task<RespuestaDto<TransaccionRespuestaAccionDto>> EditarAsync(Guid id, EditarTransaccionDto dto);
        Task<RespuestaDto<TransaccionRespuestaAccionDto>> EliminarAsync(Guid id);
        Task<RespuestaDto<ResumenFinancieroDto>> ObtenerResumenAsync(Guid usuarioId);
    }
}
