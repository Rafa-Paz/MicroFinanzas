namespace Microfinanzas.API.Dtos.Prestamos
{
    public class PrestamoDetalleDto
    {
        public Guid Id { get; set; }
        public Guid UsuarioId { get; set; }
        public decimal MontoPrincipal { get; set; }
        public decimal TasaInteresAnual { get; set; }
        public int PlazoMeses { get; set; }
        public string TipoInteres { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaActualizacion { get; set; }
    }
}
