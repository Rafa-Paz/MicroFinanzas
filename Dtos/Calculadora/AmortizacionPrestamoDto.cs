namespace Microfinanzas.API.Dtos.Calculadora
{
    public class AmortizacionPrestamoDto
    {
        public decimal MontoPrincipal { get; set; }
        public decimal CuotaMensual { get; set; }
        public decimal InteresTotal { get; set; }
        public decimal PagoTotal { get; set; }
        public List<FilaAmortizacionDto> Filas { get; set; } = new();
    }
}
