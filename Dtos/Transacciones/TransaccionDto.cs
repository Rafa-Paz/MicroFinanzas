namespace Microfinanzas.API.Dtos.Transacciones
{
    public class TransaccionDto
    {
        public Guid Id { get; set; }
        public Guid UsuarioId { get; set; }
        public Guid CategoriaId { get; set; }
        public decimal Monto { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public DateTime FechaTransaccion { get; set; }
    }
}
