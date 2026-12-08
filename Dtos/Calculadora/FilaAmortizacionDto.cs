namespace Microfinanzas.API.Dtos.Calculadora
{
    public class FilaAmortizacionDto
    {
        public int NumeroCuota { get; set; }
        public decimal CuotaMensual { get; set; }
        public decimal AbonoCapital { get; set; }
        public decimal PagoInteres { get; set; }
        public decimal SaldoRestante { get; set; }
    }
}
