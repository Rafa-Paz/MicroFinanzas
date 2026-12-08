using Microfinanzas.API.Dtos.Comun;
using Microfinanzas.API.Dtos.Calculadora;
using Microfinanzas.API.Excepciones;
using Microfinanzas.API.Constantes;

namespace Microfinanzas.API.Servicios.Calculadora
{
    public class CalculadoraFinancieraService : ICalculadoraFinancieraService
    {
        private static decimal RedondearMoneda(decimal valor)
        {
            return Math.Round(valor, 2, MidpointRounding.AwayFromZero);
        }

        private static void ValidarParametros(SolicitudCalculoInteresDto dto)
        {
            if (dto.MontoPrincipal <= 0 || dto.MontoPrincipal > 1000000000000m ||
                dto.TasaInteresAnual <= 0 || dto.TasaInteresAnual > 1000 ||
                dto.PlazoMeses is < 1 or > 600 ||
                dto.PeriodosCapitalizacionPorAnio is < 1 or > 365)
            {
                throw new SolicitudInvalidaException("Los parámetros financieros están fuera de rango.");
            }
        }

        public async Task<RespuestaDto<ResultadoCalculoInteresDto>> CalcularInteresSimpleAsync(SolicitudCalculoInteresDto dto)
        {
            ValidarParametros(dto);

            decimal interes = RedondearMoneda(dto.MontoPrincipal * (dto.TasaInteresAnual / 100m) * (dto.PlazoMeses / 12m));
            decimal montoTotal = RedondearMoneda(dto.MontoPrincipal + interes);

            var resultado = new ResultadoCalculoInteresDto
            {
                MontoPrincipal = dto.MontoPrincipal,
                InteresTotal = interes,
                MontoTotal = montoTotal,
                CuotaMensual = RedondearMoneda(montoTotal / dto.PlazoMeses)
            };

            return await Task.FromResult(RespuestaDto<ResultadoCalculoInteresDto>.Ok(resultado, MensajeRespuestaConstante.Calculado));
        }

        private static decimal CalcularMontoCompuesto(decimal principal, double tasaPeriodo, double periodos)
        {
            double resultado = (double)principal * Math.Pow(1 + tasaPeriodo, periodos);
            if (!double.IsFinite(resultado) || resultado >= (double)decimal.MaxValue)
                throw new ReglaNegocioException("El resultado excede el rango monetario permitido.");

            return RedondearMoneda((decimal)resultado);
        }

        public async Task<RespuestaDto<ResultadoCalculoInteresDto>> CalcularInteresCompuestoAsync(SolicitudCalculoInteresDto dto)
        {
            ValidarParametros(dto);

            double tasaPeriodo = (double)dto.TasaInteresAnual / 100.0 / dto.PeriodosCapitalizacionPorAnio;
            double totalPeriodos = (dto.PlazoMeses / 12.0) * dto.PeriodosCapitalizacionPorAnio;

            decimal montoTotal = CalcularMontoCompuesto(dto.MontoPrincipal, tasaPeriodo, totalPeriodos);

            var resultado = new ResultadoCalculoInteresDto
            {
                MontoPrincipal = dto.MontoPrincipal,
                MontoTotal = montoTotal,
                InteresTotal = RedondearMoneda(montoTotal - dto.MontoPrincipal),
                CuotaMensual = RedondearMoneda(montoTotal / dto.PlazoMeses)
            };

            decimal saldoAnterior = dto.MontoPrincipal;
            for (int i = 1; i <= Math.Ceiling(totalPeriodos); i++)
            {
                decimal saldoActual = CalcularMontoCompuesto(dto.MontoPrincipal, tasaPeriodo, Math.Min(i, totalPeriodos));
                resultado.Periodos.Add(new PeriodoInteresDto
                {
                    Periodo = i,
                    Interes = RedondearMoneda(saldoActual - saldoAnterior),
                    Saldo = saldoActual
                });
                saldoAnterior = saldoActual;
            }

            return await Task.FromResult(RespuestaDto<ResultadoCalculoInteresDto>.Ok(resultado, MensajeRespuestaConstante.Calculado));
        }

        public async Task<RespuestaDto<AmortizacionPrestamoDto>> SimularPrestamoAsync(SolicitudCalculoInteresDto dto)
        {
            ValidarParametros(dto);

            decimal principal = RedondearMoneda(dto.MontoPrincipal);
            if (principal == 0)
                throw new SolicitudInvalidaException("El capital mínimo debe ser 0.01.");

            decimal tasaMensual = dto.TasaInteresAnual / 1200m;
            int meses = dto.PlazoMeses;
            bool esSimple = dto.TipoInteres == "Simple";

            decimal interesFijo = RedondearMoneda(principal * tasaMensual);
            double denominador = 1 - Math.Pow(1 + (double)tasaMensual, -meses);

            decimal cuota = esSimple
                ? RedondearMoneda((principal / meses) + interesFijo)
                : RedondearMoneda(denominador == 0 ? principal / meses : principal * tasaMensual / (decimal)denominador);

            var resultado = new AmortizacionPrestamoDto
            {
                MontoPrincipal = principal,
                CuotaMensual = cuota
            };

            decimal saldo = principal;
            for (int i = 1; i <= meses; i++)
            {
                decimal interesMes = saldo == 0 ? 0 : (esSimple ? interesFijo : RedondearMoneda(saldo * tasaMensual));
                decimal abonoCapital = i == meses ? saldo : Math.Min(saldo, Math.Max(0, cuota - interesMes));
                saldo -= abonoCapital;

                resultado.Filas.Add(new FilaAmortizacionDto
                {
                    NumeroCuota = i,
                    CuotaMensual = abonoCapital + interesMes,
                    AbonoCapital = abonoCapital,
                    PagoInteres = interesMes,
                    SaldoRestante = saldo
                });
            }

            resultado.InteresTotal = resultado.Filas.Sum(x => x.PagoInteres);
            resultado.PagoTotal = resultado.Filas.Sum(x => x.CuotaMensual);

            return await Task.FromResult(RespuestaDto<AmortizacionPrestamoDto>.Ok(resultado, MensajeRespuestaConstante.Calculado));
        }
    }
}
