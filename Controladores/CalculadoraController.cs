using Microsoft.AspNetCore.Mvc;
using Microfinanzas.API.Servicios.Calculadora;
using Microfinanzas.API.Dtos.Comun;
using Microfinanzas.API.Dtos.Calculadora;

namespace Microfinanzas.API.Controladores
{
    [ApiController]
    [Route("api/calculadora")]
    public class CalculadoraController : ControllerBase
    {
        private readonly ICalculadoraFinancieraService _calculadoraService;

        public CalculadoraController(ICalculadoraFinancieraService calculadoraService)
        {
            _calculadoraService = calculadoraService;
        }

        [HttpPost("interes-simple")]
        public async Task<ActionResult<RespuestaDto<ResultadoCalculoInteresDto>>> CalcularInteresSimple(SolicitudCalculoInteresDto dto)
        {
            var respuesta = await _calculadoraService.CalcularInteresSimpleAsync(dto);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }

        [HttpPost("interes-compuesto")]
        public async Task<ActionResult<RespuestaDto<ResultadoCalculoInteresDto>>> CalcularInteresCompuesto(SolicitudCalculoInteresDto dto)
        {
            var respuesta = await _calculadoraService.CalcularInteresCompuestoAsync(dto);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }

        [HttpPost("simulacion-prestamo")]
        public async Task<ActionResult<RespuestaDto<AmortizacionPrestamoDto>>> SimularPrestamo(SolicitudCalculoInteresDto dto)
        {
            dto.TipoInteres = "Compuesto";
            var respuesta = await _calculadoraService.SimularPrestamoAsync(dto);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }
    }
}
