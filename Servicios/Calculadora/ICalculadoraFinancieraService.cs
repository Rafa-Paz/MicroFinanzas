using Microfinanzas.API.Dtos.Comun;
using Microfinanzas.API.Dtos.Calculadora;

namespace Microfinanzas.API.Servicios.Calculadora
{
    public interface ICalculadoraFinancieraService
    {
        Task<RespuestaDto<ResultadoCalculoInteresDto>> CalcularInteresSimpleAsync(SolicitudCalculoInteresDto dto);
        Task<RespuestaDto<ResultadoCalculoInteresDto>> CalcularInteresCompuestoAsync(SolicitudCalculoInteresDto dto);
        Task<RespuestaDto<AmortizacionPrestamoDto>> SimularPrestamoAsync(SolicitudCalculoInteresDto dto);
    }
}
