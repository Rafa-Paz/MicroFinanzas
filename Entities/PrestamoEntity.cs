using System.ComponentModel.DataAnnotations.Schema;

namespace Microfinanzas.API.Entidades
{
    [Table("prestamos")]
    public class PrestamoEntity : EntidadBase
    {
        [Column("usuario_id")]
        public Guid UsuarioId { get; set; }

        [Column("monto_principal")]
        public decimal MontoPrincipal { get; set; }

        [Column("tasa_interes_anual")]
        public decimal TasaInteresAnual { get; set; }

        [Column("plazo_meses")]
        public int PlazoMeses { get; set; }

        [Column("tipo_interes")]
        public string TipoInteres { get; set; } = string.Empty;

        [Column("estado")]
        public string Estado { get; set; } = string.Empty;

        [Column("fecha_inicio")]
        public DateTime FechaInicio { get; set; }

        [ForeignKey(nameof(UsuarioId))]
        public virtual UsuarioEntity Usuario { get; set; } = null!;
    }
}