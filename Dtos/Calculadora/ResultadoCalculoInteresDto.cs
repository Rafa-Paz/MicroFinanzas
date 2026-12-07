namespace Microfinanzas.API.Dtos.Calculadora
{
    public class ResultadoCalculoInteresDto
    {
        public decimal MontoPrincipal { get; set; }
        public decimal InteresTotal { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal CuotaMensual { get; set; }
        public List<PeriodoInteresDto> Periodos { get; set; } = new();
    }
}
