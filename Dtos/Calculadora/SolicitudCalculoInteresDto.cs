using System.ComponentModel.DataAnnotations;
using Microfinanzas.API.Validaciones;

namespace Microfinanzas.API.Dtos.Calculadora
{
    public class SolicitudCalculoInteresDto
    {
        [MontoPositivo]
        public decimal MontoPrincipal { get; set; }

        [MontoPositivo]
        [Range(0.000001, 1000)]
        public decimal TasaInteresAnual { get; set; }

        [Range(1, 600)]
        public int PlazoMeses { get; set; }

        [Range(1, 365)]
        public int PeriodosCapitalizacionPorAnio { get; set; } = 12;

        [AllowedValues("Simple", "Compuesto")]
        public string TipoInteres { get; set; } = "Compuesto";
    }
}
