
using Microsoft.EntityFrameworkCore;
using Microfinanzas.API.BaseDeDatos;
using Microfinanzas.API.Entidades;
using Microfinanzas.API.Dtos.Comun;
using Microfinanzas.API.Dtos.Categorias;
using Microfinanzas.API.Excepciones;
using Microfinanzas.API.Mapeadores;
using Microfinanzas.API.Constantes;

namespace Microfinanzas.API.Servicios.Categorias
{
    public class CategoriaService : ICategoriaService
    {
        private readonly MicrofinanzasDbContext _context;
        private readonly IConfiguration _configuracion;

        public CategoriaService(
            MicrofinanzasDbContext context,
            IConfiguration configuracion)
        {
            _context = context;
            _configuracion = configuracion;
        }

        // Listar categorias con paginacion
        public async Task<RespuestaDto<PaginaDto<CategoriaDto>>> ObtenerPaginaAsync(
            int pagina = 1,
            int? tamanoPagina = null,
            string? terminoBusqueda = null,
            string? tipo = null)
        {
            IQueryable<CategoriaEntity> consulta =
                _context.Categorias.AsNoTracking();

            if (tipo is not null)
            {
                ValidarTipo(tipo);
                consulta = consulta.Where(x => x.Tipo == tipo);
            }

            if (!string.IsNullOrWhiteSpace(terminoBusqueda))
            {
                var termino = terminoBusqueda.Trim().ToLowerInvariant();

                consulta = consulta.Where(x =>
                    x.Nombre.ToLower().Contains(termino) ||
                    x.Descripcion.ToLower().Contains(termino));
            }

            var paginaDto = await Paginacion.LeerAsync(
                consulta,
                pagina,
                tamanoPagina,
                _configuracion,
                categorias => categorias
                    .Select(CategoriaMapeador.ToDto).ToList());

            return RespuestaDto<PaginaDto<CategoriaDto>>.Ok(
                paginaDto,
                MensajeRespuestaConstante.Listado);
        }

        // Buscar categoria por ID
        private async Task<CategoriaEntity> BuscarPorIdAsync(Guid id)
        {
            var entidad = await _context.Categorias.FindAsync(id);

            if (entidad is null)
                throw new NoEncontradoException(
                    MensajeRespuestaConstante.NoEncontrado);

            return entidad;
        }

        // Validar tipo de categoria
        private static void ValidarTipo(string tipo)
        {
            if (tipo is not ("Ingreso" or "Egreso"))
            {
                throw new SolicitudInvalidaException(
                    "El tipo debe ser 'Ingreso' o 'Egreso'.");
            }
        }

        // Validar categorias duplicadas
        private async Task ValidarDuplicadosAsync(
            string nombre, string tipo, Guid? id = null)
        {
            var consulta = _context.Categorias.AsQueryable();

            if (id.HasValue)
                consulta = consulta.Where(x => x.Id != id.Value);

            var nombreNormalizado = nombre.Trim().ToLowerInvariant();

            if (await consulta.AnyAsync(x =>
                x.Nombre.ToLower() == nombreNormalizado &&
                x.Tipo == tipo))
            {
                throw new SolicitudInvalidaException(
                    "Ya existe una categoria con este nombre y tipo.");
            }
        }

        // Obtener una categoria
        public async Task<RespuestaDto<CategoriaDto>> ObtenerUnoAsync(
            Guid id)
        {
            var entidad = await BuscarPorIdAsync(id);

            return RespuestaDto<CategoriaDto>.Ok(
                CategoriaMapeador.ToDto(entidad),
                MensajeRespuestaConstante.Encontrado);
        }

        // Crear categoria
        public async Task<RespuestaDto<CategoriaRespuestaAccionDto>> CrearAsync(
            CrearCategoriaDto dto)
        {
            ValidarTipo(dto.Tipo);

            await ValidarDuplicadosAsync(dto.Nombre, dto.Tipo);

            var entidad = CategoriaMapeador.ToEntity(dto);
            entidad.Nombre = dto.Nombre.Trim();

            _context.Categorias.Add(entidad);

            await _context.SaveChangesAsync();

            return RespuestaDto<CategoriaRespuestaAccionDto>.Ok(
                new CategoriaRespuestaAccionDto
                {
                    Id = entidad.Id,
                    Mensaje = MensajeRespuestaConstante.Creado
                },
                MensajeRespuestaConstante.Creado,
                CodigoEstadoHttpConstante.Creado);
        }

        // Editar categoria
        public async Task<RespuestaDto<CategoriaRespuestaAccionDto>> EditarAsync(
            Guid id, EditarCategoriaDto dto)
        {
            var entidad = await BuscarPorIdAsync(id);

            ValidarTipo(dto.Tipo);

            await ValidarDuplicadosAsync(dto.Nombre, dto.Tipo, id);

            if (entidad.Tipo != dto.Tipo &&
                await _context.Transacciones.AnyAsync(
                    x => x.CategoriaId == id))
            {
                throw new SolicitudInvalidaException(
                    "No se puede cambiar el tipo de una categoria con transacciones asociadas.");
            }

            CategoriaMapeador.Actualizar(entidad, dto);
            entidad.Nombre = dto.Nombre.Trim();

            await _context.SaveChangesAsync();

            return RespuestaDto<CategoriaRespuestaAccionDto>.Ok(
                new CategoriaRespuestaAccionDto
                {
                    Id = entidad.Id,
                    Mensaje = MensajeRespuestaConstante.Editado
                },
                MensajeRespuestaConstante.Editado);
        }

        // Eliminar categoria
        public async Task<RespuestaDto<CategoriaRespuestaAccionDto>> EliminarAsync(
            Guid id)
        {
            var entidad = await BuscarPorIdAsync(id);

            bool tieneTransacciones = await _context.Transacciones
                .AnyAsync(x => x.CategoriaId == id);

            if (tieneTransacciones)
            {
                throw new SolicitudInvalidaException(
                    "No se puede eliminar una categoria con transacciones asociadas.");
            }

            _context.Categorias.Remove(entidad);

            await _context.SaveChangesAsync();

            return RespuestaDto<CategoriaRespuestaAccionDto>.Ok(
                new CategoriaRespuestaAccionDto
                {
                    Id = entidad.Id,
                    Mensaje = MensajeRespuestaConstante.Eliminado
                },
                MensajeRespuestaConstante.Eliminado);
        }
    }
}

