
using Microfinanzas.API.Dtos.Comun;
using Microfinanzas.API.Dtos.Usuarios;

namespace Microfinanzas.API.Servicios.Usuarios
{
    public interface IUsuarioService
    {
        Task<RespuestaDto<PaginaDto<UsuarioDto>>> ObtenerPaginaAsync(
            int pagina = 1,
            int? tamanoPagina = null,
            string? terminoBusqueda = null);

        Task<RespuestaDto<UsuarioDto>> ObtenerUnoAsync(Guid id);

        Task<RespuestaDto<UsuarioRespuestaAccionDto>> CrearAsync(
            CrearUsuarioDto dto);

        Task<RespuestaDto<UsuarioRespuestaAccionDto>> EditarAsync(
            Guid id, EditarUsuarioDto dto);

        Task<RespuestaDto<UsuarioRespuestaAccionDto>> EliminarAsync(Guid id);
    }
}

