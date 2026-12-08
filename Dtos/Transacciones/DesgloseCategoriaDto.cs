namespace Microfinanzas.API.Dtos.Transacciones
{
    public class DesgloseCategoriaDto
    {
        public Guid CategoriaId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public decimal Porcentaje { get; set; }
    }
}
