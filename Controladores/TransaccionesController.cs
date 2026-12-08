using Microsoft.AspNetCore.Mvc;
using Microfinanzas.API.Servicios.Transacciones;
using Microfinanzas.API.Dtos.Comun;
using Microfinanzas.API.Dtos.Transacciones;

namespace Microfinanzas.API.Controladores
{
    [ApiController]
    [Route("api/transacciones")]
    public class TransaccionesController : ControllerBase
    {
        private readonly ITransaccionService _transaccionService;

        public TransaccionesController(ITransaccionService transaccionService)
        {
            _transaccionService = transaccionService;
        }

        [HttpGet]
        public async Task<ActionResult<RespuestaDto<PaginaDto<TransaccionDto>>>> ObtenerTodas(
            int pagina = 1,
            int? tamanoPagina = null,
            string? terminoBusqueda = null,
            Guid? usuarioId = null,
            Guid? categoriaId = null,
            string? tipo = null,
            DateTime? fechaDesde = null,
            DateTime? fechaHasta = null)
        {
            var respuesta = await _transaccionService.ObtenerPaginaAsync(pagina, tamanoPagina, terminoBusqueda, usuarioId, categoriaId, tipo, fechaDesde, fechaHasta);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<RespuestaDto<TransaccionDetalleDto>>> ObtenerUna(Guid id)
        {
            var respuesta = await _transaccionService.ObtenerUnoAsync(id);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }

        [HttpPost]
        public async Task<ActionResult<RespuestaDto<TransaccionRespuestaAccionDto>>> Crear(CrearTransaccionDto dto)
        {
            var respuesta = await _transaccionService.CrearAsync(dto);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<RespuestaDto<TransaccionRespuestaAccionDto>>> Editar(Guid id, EditarTransaccionDto dto)
        {
            var respuesta = await _transaccionService.EditarAsync(id, dto);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<RespuestaDto<TransaccionRespuestaAccionDto>>> Eliminar(Guid id)
        {
            var respuesta = await _transaccionService.EliminarAsync(id);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }

        [HttpGet("resumen/{usuarioId:guid}")]
        public async Task<ActionResult<RespuestaDto<ResumenFinancieroDto>>> ObtenerResumen(Guid usuarioId)
        {
            var respuesta = await _transaccionService.ObtenerResumenAsync(usuarioId);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }
    }
}
