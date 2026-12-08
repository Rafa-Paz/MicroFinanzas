using Microsoft.AspNetCore.Mvc;
using Microfinanzas.API.Servicios.Usuarios;
using Microfinanzas.API.Dtos.Comun;
using Microfinanzas.API.Dtos.Usuarios;

namespace Microfinanzas.API.Controladores
{
    [ApiController]
    [Route("api/usuarios")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuariosController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        public async Task<ActionResult<RespuestaDto<PaginaDto<UsuarioDto>>>> ObtenerTodos(int pagina = 1, int? tamanoPagina = null, string? terminoBusqueda = null)
        {
            var respuesta = await _usuarioService.ObtenerPaginaAsync(pagina, tamanoPagina, terminoBusqueda);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<RespuestaDto<UsuarioDto>>> ObtenerUno(Guid id)
        {
            var respuesta = await _usuarioService.ObtenerUnoAsync(id);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }

        [HttpPost]
        public async Task<ActionResult<RespuestaDto<UsuarioRespuestaAccionDto>>> Crear(CrearUsuarioDto dto)
        {
            var respuesta = await _usuarioService.CrearAsync(dto);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<RespuestaDto<UsuarioRespuestaAccionDto>>> Editar(Guid id, EditarUsuarioDto dto)
        {
            var respuesta = await _usuarioService.EditarAsync(id, dto);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<RespuestaDto<UsuarioRespuestaAccionDto>>> Eliminar(Guid id)
        {
            var respuesta = await _usuarioService.EliminarAsync(id);
            return StatusCode(respuesta.CodigoEstado, respuesta);
        }
    }
}
