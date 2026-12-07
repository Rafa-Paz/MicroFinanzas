using Microsoft.AspNetCore.Mvc;
using Microfinanzas.API.Servicios.Prestamos;
using Microfinanzas.API.Dtos.Comun;
using Microfinanzas.API.Dtos.Prestamos;
using Microfinanzas.API.Dtos.Calculadora;

namespace Microfinanzas.API.Controladores
{
    [ApiController]
    [Route("api/prestamos")]
    public class PrestamosController : ControllerBase
    {
        private readonly IPrestamoService _prestamoService;

        public PrestamosController(IPrestamoService prestamoService)
        {
            _prestamoService = prestamoService;
        }

        [HttpGet]
        public async Task<ActionResult<RespuestaDto<PaginaDto<PrestamoDto>>>> ObtenerTodos(int pagina = 1, int? tamanoPagina = null, string? terminoBusqueda = null, Guid? usuarioId = null)
        {
            var respuesta = await _prestamoService.ObtenerPaginaAsync(pagina, tamanoPagina, terminoBusqueda, usuarioId);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<RespuestaDto<PrestamoDetalleDto>>> ObtenerUno(Guid id)
        {
            var respuesta = await _prestamoService.ObtenerUnoAsync(id);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }

        [HttpPost]
        public async Task<ActionResult<RespuestaDto<PrestamoRespuestaAccionDto>>> Crear(CrearPrestamoDto dto)
        {
            var respuesta = await _prestamoService.CrearAsync(dto);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<RespuestaDto<PrestamoRespuestaAccionDto>>> Editar(Guid id, EditarPrestamoDto dto)
        {
            var respuesta = await _prestamoService.EditarAsync(id, dto);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<RespuestaDto<PrestamoRespuestaAccionDto>>> Eliminar(Guid id)
        {
            var respuesta = await _prestamoService.EliminarAsync(id);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }

        [HttpGet("{id:guid}/amortizacion")]
        public async Task<ActionResult<RespuestaDto<AmortizacionPrestamoDto>>> ObtenerAmortizacion(Guid id)
        {
            var respuesta = await _prestamoService.ObtenerAmortizacionAsync(id);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }
    }
}
