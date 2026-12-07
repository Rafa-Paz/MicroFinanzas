using System.ComponentModel.DataAnnotations.Schema;

namespace Microfinanzas.API.Entidades
{
    [Table("usuarios")]
    public class UsuarioEntity : EntidadBase
    {
        [Column("nombres")]
        public string Nombres { get; set; } = string.Empty;

        [Column("apellidos")]
        public string Apellidos { get; set; } = string.Empty;

        [Column("dni")]
        public string DNI { get; set; } = string.Empty;

        [Column("correo")]
        public string Correo { get; set; } = string.Empty;

        [Column("meta_ingreso_mensual")]
        public decimal MetaIngresoMensual { get; set; }

        public virtual ICollection<TransaccionEntity> Transacciones { get; set; } = new List<TransaccionEntity>();

        public virtual ICollection<PrestamoEntity> Prestamos { get; set; } = new List<PrestamoEntity>();
    }
}
