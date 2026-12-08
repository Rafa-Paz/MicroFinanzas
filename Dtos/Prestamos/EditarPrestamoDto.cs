using System.ComponentModel.DataAnnotations;
using Microfinanzas.API.Validaciones;

namespace Microfinanzas.API.Dtos.Prestamos
{
    public class EditarPrestamoDto
    {
        public Guid UsuarioId { get; set; }

        [MontoPositivo]
        public decimal MontoPrincipal { get; set; }

        [MontoPositivo]
        [Range(0.000001, 1000)]
        public decimal TasaInteresAnual { get; set; }

        [Range(1, 600)]
        public int PlazoMeses { get; set; }

        [Required]
        [AllowedValues("Simple", "Compuesto")]
        public string TipoInteres { get; set; } = string.Empty;

        [Required]
        [AllowedValues("Activo", "Pagado", "Simulado")]
        public string Estado { get; set; } = string.Empty;

        public DateTime FechaInicio { get; set; }
    }
}
