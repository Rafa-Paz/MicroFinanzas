
using Microsoft.EntityFrameworkCore;
using Microfinanzas.API.BaseDeDatos;
using Microfinanzas.API.Entidades;
using Microfinanzas.API.Dtos.Comun;
using Microfinanzas.API.Dtos.Usuarios;
using Microfinanzas.API.Excepciones;
using Microfinanzas.API.Mapeadores;
using Microfinanzas.API.Constantes;

namespace Microfinanzas.API.Servicios.Usuarios
{
    public class UsuarioService : IUsuarioService
    {
        private readonly MicrofinanzasDbContext _context;
        private readonly IConfiguration _configuracion;

        public UsuarioService(
            MicrofinanzasDbContext context,
            IConfiguration configuracion)
        {
            _context = context;
            _configuracion = configuracion;
        }

        // Listar usuarios con paginacion
        public async Task<RespuestaDto<PaginaDto<UsuarioDto>>> ObtenerPaginaAsync(
            int pagina = 1,
            int? tamanoPagina = null,
            string? terminoBusqueda = null)
        {
            IQueryable<UsuarioEntity> consulta =
                _context.Usuarios.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(terminoBusqueda))
            {
                var termino = terminoBusqueda.Trim().ToLowerInvariant();

                consulta = consulta.Where(x =>
                    x.Nombres.ToLower().Contains(termino) ||
                    x.Apellidos.ToLower().Contains(termino) ||
                    x.DNI.Contains(termino) ||
                    x.Correo.ToLower().Contains(termino));
            }

            var paginaDto = await Paginacion.LeerAsync(
                consulta,
                pagina,
                tamanoPagina,
                _configuracion,
                usuarios => usuarios
                    .Select(UsuarioMapeador.ToDto).ToList());

            return RespuestaDto<PaginaDto<UsuarioDto>>.Ok(
                paginaDto,
                MensajeRespuestaConstante.Listado);
        }

        // Buscar usuario por ID
        private async Task<UsuarioEntity> BuscarPorIdAsync(Guid id)
        {
            var entidad = await _context.Usuarios.FindAsync(id);

            if (entidad is null)
                throw new NoEncontradoException(
                    MensajeRespuestaConstante.NoEncontrado);

            return entidad;
        }

        // Obtener un usuario
        public async Task<RespuestaDto<UsuarioDto>> ObtenerUnoAsync(Guid id)
        {
            var entidad = await BuscarPorIdAsync(id);

            return RespuestaDto<UsuarioDto>.Ok(
                UsuarioMapeador.ToDto(entidad),
                MensajeRespuestaConstante.Encontrado);
        }

        // Validar DNI y correo duplicados
        private async Task ValidarDuplicadosAsync(
            string dni, string correo, Guid? id = null)
        {
            var consulta = _context.Usuarios.AsQueryable();

            if (id.HasValue)
                consulta = consulta.Where(x => x.Id != id.Value);

            if (await consulta.AnyAsync(x => x.DNI == dni.Trim()))
            {
                throw new SolicitudInvalidaException(
                    "Ya existe un usuario con este DNI.");
            }

            var correoNormalizado = correo.Trim().ToLowerInvariant();

            if (await consulta.AnyAsync(x =>
                x.Correo.ToLower() == correoNormalizado))
            {
                throw new SolicitudInvalidaException(
                    "Ya existe un usuario con este correo.");
            }
        }

        // Crear usuario
        public async Task<RespuestaDto<UsuarioRespuestaAccionDto>> CrearAsync(
            CrearUsuarioDto dto)
        {
            await ValidarDuplicadosAsync(dto.DNI, dto.Correo);

            var entidad = UsuarioMapeador.ToEntity(dto);

            entidad.DNI = dto.DNI.Trim();
            entidad.Correo = dto.Correo.Trim().ToLowerInvariant();

            _context.Usuarios.Add(entidad);
            await _context.SaveChangesAsync();

            return RespuestaDto<UsuarioRespuestaAccionDto>.Ok(
                new UsuarioRespuestaAccionDto
                {
                    Id = entidad.Id,
                    Mensaje = MensajeRespuestaConstante.Creado
                },
                MensajeRespuestaConstante.Creado,
                CodigoEstadoHttpConstante.Creado);
        }

        // Editar usuario
        public async Task<RespuestaDto<UsuarioRespuestaAccionDto>> EditarAsync(
            Guid id, EditarUsuarioDto dto)
        {
            var entidad = await BuscarPorIdAsync(id);

            await ValidarDuplicadosAsync(dto.DNI, dto.Correo, id);

            UsuarioMapeador.Actualizar(entidad, dto);

            entidad.DNI = dto.DNI.Trim();
            entidad.Correo = dto.Correo.Trim().ToLowerInvariant();

            await _context.SaveChangesAsync();

            return RespuestaDto<UsuarioRespuestaAccionDto>.Ok(
                new UsuarioRespuestaAccionDto
                {
                    Id = entidad.Id,
                    Mensaje = MensajeRespuestaConstante.Editado
                },
                MensajeRespuestaConstante.Editado);
        }

        // Eliminar usuario
        public async Task<RespuestaDto<UsuarioRespuestaAccionDto>> EliminarAsync(
            Guid id)
        {
            var entidad = await BuscarPorIdAsync(id);

            bool tieneTransacciones = await _context.Transacciones
                .AnyAsync(x => x.UsuarioId == id);

            bool tienePrestamos = await _context.Prestamos
                .AnyAsync(x => x.UsuarioId == id);

            if (tieneTransacciones || tienePrestamos)
            {
                throw new SolicitudInvalidaException(
                    "No se puede eliminar un usuario con transacciones o prestamos asociados.");
            }

            _context.Usuarios.Remove(entidad);
            await _context.SaveChangesAsync();

            return RespuestaDto<UsuarioRespuestaAccionDto>.Ok(
                new UsuarioRespuestaAccionDto
                {
                    Id = entidad.Id,
                    Mensaje = MensajeRespuestaConstante.Eliminado
                },
                MensajeRespuestaConstante.Eliminado);
        }
    }
}

