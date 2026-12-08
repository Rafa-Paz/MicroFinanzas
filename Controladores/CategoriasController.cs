using Microsoft.AspNetCore.Mvc;
using Microfinanzas.API.Servicios.Categorias;
using Microfinanzas.API.Dtos.Comun;
using Microfinanzas.API.Dtos.Categorias;

namespace Microfinanzas.API.Controladores
{
    [ApiController]
    [Route("api/categorias")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        public async Task<ActionResult<RespuestaDto<PaginaDto<CategoriaDto>>>> ObtenerTodas(int pagina = 1, int? tamanoPagina = null, string? terminoBusqueda = null, string? tipo = null)
        {
            var respuesta = await _categoriaService.ObtenerPaginaAsync(pagina, tamanoPagina, terminoBusqueda, tipo);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<RespuestaDto<CategoriaDto>>> ObtenerUna(Guid id)
        {
            var respuesta = await _categoriaService.ObtenerUnoAsync(id);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }

        [HttpPost]
        public async Task<ActionResult<RespuestaDto<CategoriaRespuestaAccionDto>>> Crear(CrearCategoriaDto dto)
        {
            var respuesta = await _categoriaService.CrearAsync(dto);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<RespuestaDto<CategoriaRespuestaAccionDto>>> Editar(Guid id, EditarCategoriaDto dto)
        {
            var respuesta = await _categoriaService.EditarAsync(id, dto);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<RespuestaDto<CategoriaRespuestaAccionDto>>> Eliminar(Guid id)
        {
            var respuesta = await _categoriaService.EliminarAsync(id);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }
    }
}