namespace Microfinanzas.API.Dtos.Prestamos
{
    public class PrestamoDto
    {
        public Guid Id { get; set; }
        public Guid UsuarioId { get; set; }
        public decimal MontoPrincipal { get; set; }
        public decimal TasaInteresAnual { get; set; }
        public int PlazoMeses { get; set; }
        public string TipoInteres { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
    }
}
