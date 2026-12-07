using System.ComponentModel.DataAnnotations;
using Microfinanzas.API.Validaciones;

namespace Microfinanzas.API.Dtos.Transacciones
{
    public class EditarTransaccionDto
    {
        public Guid UsuarioId { get; set; }

        public Guid CategoriaId { get; set; }

        [MontoPositivo]
        public decimal Monto { get; set; }

        [Required]
        [StringLength(500)]
        public string Descripcion { get; set; } = string.Empty;

        public DateTime FechaTransaccion { get; set; }
    }
}
