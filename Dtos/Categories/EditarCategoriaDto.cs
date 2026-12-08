using System.ComponentModel.DataAnnotations;

namespace Microfinanzas.API.Dtos.Categorias
{
    public class EditarCategoriaDto
    {
        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [AllowedValues("Ingreso", "Egreso")]
        public string Tipo { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Descripcion { get; set; } = string.Empty;
    }
}
