namespace Microfinanzas.API.Dtos.Usuarios
{
    public class UsuarioDto
    {
        public Guid Id { get; set; }
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string DNI { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public decimal MetaIngresoMensual { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaActualizacion { get; set; }
    }
}
