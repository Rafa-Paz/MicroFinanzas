using System.ComponentModel.DataAnnotations.Schema;

namespace Microfinanzas.API.Entidades
{
    [Table("categorias")]
    public class CategoriaEntity : EntidadBase
    {
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Column("tipo")]
        public string Tipo { get; set; } = string.Empty;

        [Column("descripcion")]
        public string Descripcion { get; set; } = string.Empty;

        public virtual ICollection<TransaccionEntity> Transacciones { get; set; } = new List<TransaccionEntity>();
    }
}
