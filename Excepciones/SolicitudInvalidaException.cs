namespace Microfinanzas.API.Excepciones
{
    public class SolicitudInvalidaException : Exception
    {
        public SolicitudInvalidaException(string mensaje) : base(mensaje)
        {
        }
    }
}
