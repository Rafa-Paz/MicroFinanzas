using Microfinanzas.API.Dtos.Comun;
using Microfinanzas.API.Dtos.Prestamos;
using Microfinanzas.API.Dtos.Calculadora;

namespace Microfinanzas.API.Servicios.Prestamos
{
    public interface IPrestamoService
    {
        Task<RespuestaDto<PaginaDto<PrestamoDto>>> ObtenerPaginaAsync(int pagina = 1, int? tamanoPagina = null, string? terminoBusqueda = null, Guid? usuarioId = null);
        Task<RespuestaDto<PrestamoDetalleDto>> ObtenerUnoAsync(Guid id);
        Task<RespuestaDto<PrestamoRespuestaAccionDto>> CrearAsync(CrearPrestamoDto dto);
        Task<RespuestaDto<PrestamoRespuestaAccionDto>> EditarAsync(Guid id, EditarPrestamoDto dto);
        Task<RespuestaDto<PrestamoRespuestaAccionDto>> EliminarAsync(Guid id);
        Task<RespuestaDto<AmortizacionPrestamoDto>> ObtenerAmortizacionAsync(Guid id);
    }
}
