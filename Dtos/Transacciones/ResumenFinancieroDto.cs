namespace Microfinanzas.API.Dtos.Transacciones
{
    public class ResumenFinancieroDto
    {
        public decimal TotalIngresos { get; set; }
        public decimal TotalEgresos { get; set; }
        public decimal SaldoNeto { get; set; }
        public decimal TasaAhorro { get; set; }
        public List<DesgloseCategoriaDto> Categorias { get; set; } = new();
    }
}
