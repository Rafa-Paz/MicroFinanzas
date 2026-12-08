namespace Microfinanzas.API.Dtos.Transacciones
{
    public class TransaccionDetalleDto
    {
        public Guid Id { get; set; }
        public Guid UsuarioId { get; set; }
        public Guid CategoriaId { get; set; }
        public decimal Monto { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaTransaccion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaActualizacion { get; set; }
    }
}
