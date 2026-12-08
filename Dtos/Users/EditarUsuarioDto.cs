using System.ComponentModel.DataAnnotations;
using Microfinanzas.API.Validaciones;

namespace Microfinanzas.API.Dtos.Usuarios
{
    public class EditarUsuarioDto
    {
        [Required]
        [StringLength(100)]
        public string Nombres { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Apellidos { get; set; } = string.Empty;

        [Required]
        public string DNI { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(254)]
        public string Correo { get; set; } = string.Empty;

        [MontoPositivo]
        public decimal MetaIngresoMensual { get; set; }
    }
}