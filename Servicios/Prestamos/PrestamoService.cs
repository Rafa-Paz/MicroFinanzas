using Microsoft.EntityFrameworkCore;
using Microfinanzas.API.BaseDeDatos;
using Microfinanzas.API.Entidades;
using Microfinanzas.API.Dtos.Comun;
using Microfinanzas.API.Dtos.Prestamos;
using Microfinanzas.API.Dtos.Calculadora;
using Microfinanzas.API.Excepciones;
using Microfinanzas.API.Mapeadores;
using Microfinanzas.API.Constantes;
using Microfinanzas.API.Servicios.Calculadora;

namespace Microfinanzas.API.Servicios.Prestamos
{
    public class PrestamoService : IPrestamoService
    {
        private readonly MicrofinanzasDbContext _context;
        private readonly IConfiguration _configuracion;
        private readonly ICalculadoraFinancieraService _calculadora;

        public PrestamoService(
            MicrofinanzasDbContext context,
            IConfiguration configuracion,
            ICalculadoraFinancieraService calculadora)
        {
            _context = context;
            _configuracion = configuracion;
            _calculadora = calculadora;
        }

        public async Task<RespuestaDto<PaginaDto<PrestamoDto>>> ObtenerPaginaAsync(int pagina = 1, int? tamanoPagina = null, string? terminoBusqueda = null, Guid? usuarioId = null)
        {
            IQueryable<PrestamoEntity> consulta = _context.Prestamos.AsNoTracking();

            if (usuarioId.HasValue)
                consulta = consulta.Where(x => x.UsuarioId == usuarioId.Value);

            if (!string.IsNullOrWhiteSpace(terminoBusqueda))
            {
                var termino = terminoBusqueda.Trim().ToLowerInvariant();
                consulta = consulta.Where(x =>
                    x.Estado.ToLower().Contains(termino) ||
                    x.TipoInteres.ToLower().Contains(termino) ||
                    x.Usuario.Nombres.ToLower().Contains(termino));
            }

            var paginaDto = await Paginacion.LeerAsync(consulta, pagina, tamanoPagina, _configuracion, PrestamoMapeador.ListaEntidadAListaDto);
            return RespuestaDto<PaginaDto<PrestamoDto>>.Ok(paginaDto, MensajeRespuestaConstante.Listado);
        }

        private async Task<PrestamoEntity> BuscarPorIdAsync(Guid id)
        {
            var entidad = await _context.Prestamos.FindAsync(id);
            if (entidad is null)
                throw new NoEncontradoException(MensajeRespuestaConstante.NoEncontrado);

            return entidad;
        }

        public async Task<RespuestaDto<PrestamoDetalleDto>> ObtenerUnoAsync(Guid id)
        {
            var entidad = await BuscarPorIdAsync(id);
            return RespuestaDto<PrestamoDetalleDto>.Ok(PrestamoMapeador.EntidadADetalleDto(entidad), MensajeRespuestaConstante.Encontrado);
        }

        private async Task ValidarUsuarioYFechaAsync(Guid usuarioId, DateTime fechaInicio)
        {
            if (!await _context.Usuarios.AnyAsync(x => x.Id == usuarioId))
                throw new NoEncontradoException("El usuario especificado no existe.");

            if (fechaInicio == default)
                throw new SolicitudInvalidaException("La fecha de inicio del préstamo es obligatoria.");
        }

        public async Task<RespuestaDto<PrestamoRespuestaAccionDto>> CrearAsync(CrearPrestamoDto dto)
        {
            await ValidarUsuarioYFechaAsync(dto.UsuarioId, dto.FechaInicio);

            var entidad = PrestamoMapeador.CrearDtoAEntidad(dto);
            _context.Prestamos.Add(entidad);
            await _context.SaveChangesAsync();

            return RespuestaDto<PrestamoRespuestaAccionDto>.Ok(
                PrestamoMapeador.EntidadARespuestaAccionDto(entidad),
                MensajeRespuestaConstante.Creado,
                CodigoEstadoHttpConstante.Creado);
        }

        public async Task<RespuestaDto<PrestamoRespuestaAccionDto>> EditarAsync(Guid id, EditarPrestamoDto dto)
        {
            var entidad = await BuscarPorIdAsync(id);
            await ValidarUsuarioYFechaAsync(dto.UsuarioId, dto.FechaInicio);

            PrestamoMapeador.EditarDtoAEntidad(dto, entidad);
            await _context.SaveChangesAsync();

            return RespuestaDto<PrestamoRespuestaAccionDto>.Ok(
                PrestamoMapeador.EntidadARespuestaAccionDto(entidad),
                MensajeRespuestaConstante.Editado);
        }

        public async Task<RespuestaDto<PrestamoRespuestaAccionDto>> EliminarAsync(Guid id)
        {
            var entidad = await BuscarPorIdAsync(id);

            _context.Prestamos.Remove(entidad);
            await _context.SaveChangesAsync();

            return RespuestaDto<PrestamoRespuestaAccionDto>.Ok(
                PrestamoMapeador.EntidadARespuestaAccionDto(entidad),
                MensajeRespuestaConstante.Eliminado);
        }

        public async Task<RespuestaDto<AmortizacionPrestamoDto>> ObtenerAmortizacionAsync(Guid id)
        {
            var entidad = await BuscarPorIdAsync(id);

            var solicitud = new SolicitudCalculoInteresDto
            {
                MontoPrincipal = entidad.MontoPrincipal,
                TasaInteresAnual = entidad.TasaInteresAnual,
                PlazoMeses = entidad.PlazoMeses,
                TipoInteres = entidad.TipoInteres
            };

            return await _calculadora.SimularPrestamoAsync(solicitud);
        }
    }
}
