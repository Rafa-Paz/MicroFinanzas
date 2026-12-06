using System.ComponentModel.DataAnnotations.Schema;

namespace Microfinanzas.API.Entidades
{
    [Table("transacciones")]
    public class TransaccionEntity : EntidadBase
    {
        [Column("usuario_id")]
        public Guid UsuarioId { get; set; }

        [Column("categoria_id")]
        public Guid CategoriaId { get; set; }

        [Column("monto")]
        public decimal Monto { get; set; }

        [Column("descripcion")]
        public string Descripcion { get; set; } = string.Empty;

        [Column("fecha_transaccion")]
        public DateTime FechaTransaccion { get; set; }

        [ForeignKey(nameof(UsuarioId))]
        public virtual UsuarioEntity Usuario { get; set; } = null!;

        [ForeignKey(nameof(CategoriaId))]
        public virtual CategoriaEntity Categoria { get; set; } = null!;
    }
}
