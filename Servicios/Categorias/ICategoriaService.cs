
using Microfinanzas.API.Dtos.Comun;
using Microfinanzas.API.Dtos.Categorias;

namespace Microfinanzas.API.Servicios.Categorias
{
    public interface ICategoriaService
    {
        Task<RespuestaDto<PaginaDto<CategoriaDto>>> ObtenerPaginaAsync(
            int pagina = 1,
            int? tamanoPagina = null,
            string? terminoBusqueda = null,
            string? tipo = null);

        Task<RespuestaDto<CategoriaDto>> ObtenerUnoAsync(Guid id);

        Task<RespuestaDto<CategoriaRespuestaAccionDto>> CrearAsync(
            CrearCategoriaDto dto);

        Task<RespuestaDto<CategoriaRespuestaAccionDto>> EditarAsync(
            Guid id, EditarCategoriaDto dto);

        Task<RespuestaDto<CategoriaRespuestaAccionDto>> EliminarAsync(
            Guid id);
    }
}
