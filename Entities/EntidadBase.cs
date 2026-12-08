using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Microfinanzas.API.Entidades
{
    public abstract class EntidadBase
    {
        [Key]
        [Column("id")]
        public Guid Id { get; set; }

        [Column("fecha_creacion")]
        public DateTime FechaCreacion { get; set; }

        [Column("creado_por_id")]
        public Guid? CreadoPorId { get; set; }

        [Column("fecha_actualizacion")]
        public DateTime? FechaActualizacion { get; set; }

        [Column("actualizado_por_id")]
        public Guid? ActualizadoPorId { get; set; }
    }
}