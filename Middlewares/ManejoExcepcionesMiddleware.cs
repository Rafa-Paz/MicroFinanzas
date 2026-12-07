using Microfinanzas.API.Excepciones;
using Microfinanzas.API.Dtos.Comun;
using Microfinanzas.API.Constantes;

namespace Microfinanzas.API.Middlewares
{
    public class ManejoExcepcionesMiddleware
    {
        private readonly RequestDelegate _siguiente;
        private readonly ILogger<ManejoExcepcionesMiddleware> _logger;

        public ManejoExcepcionesMiddleware(RequestDelegate siguiente, ILogger<ManejoExcepcionesMiddleware> logger)
        {
            _siguiente = siguiente;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext contexto)
        {
            try
            {
                await _siguiente(contexto);
            }
            catch (Exception ex)
            {
                if (contexto.Response.HasStarted)
                    throw;

                int codigo = ex switch
                {
                    NoEncontradoException => CodigoEstadoHttpConstante.NoEncontrado,
                    SolicitudInvalidaException => CodigoEstadoHttpConstante.SolicitudInvalida,
                    ReglaNegocioException => CodigoEstadoHttpConstante.EntidadNoProcesable,
                    _ => CodigoEstadoHttpConstante.ErrorInternoServidor
                };

                if (codigo == CodigoEstadoHttpConstante.ErrorInternoServidor)
                {
                    _logger.LogError(ex, "Error interno no controlado en la API.");
                }

                contexto.Response.Clear();
                contexto.Response.StatusCode = codigo;

                var respuesta = new RespuestaDto<object>
                {
                    CodigoEstado = codigo,
                    Estado = false,
                    Mensaje = codigo == CodigoEstadoHttpConstante.ErrorInternoServidor
                        ? MensajeRespuestaConstante.ErrorInterno
                        : ex.Message
                };

                await contexto.Response.WriteAsJsonAsync(respuesta);
            }
        }
    }
}
