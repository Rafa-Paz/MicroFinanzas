using System.Text.Json.Serialization;

namespace Microfinanzas.API.Dtos.Comun
{
    public class RespuestaDto<T>
    {
        [JsonIgnore]
        public int CodigoEstado { get; set; }

        public bool Estado { get; set; }

        public string? Mensaje { get; set; }

        public T? Datos { get; set; }

        public static RespuestaDto<T> Ok(T datos, string mensaje, int codigo = 200)
        {
            return new RespuestaDto<T>
            {
                CodigoEstado = codigo,
                Estado = true,
                Mensaje = mensaje,
                Datos = datos
            };
        }
    }
}
