using Microsoft.EntityFrameworkCore;
using Microfinanzas.API.BaseDeDatos;
using Microfinanzas.API.Entidades;
using Microfinanzas.API.Dtos.Comun;
using Microfinanzas.API.Dtos.Transacciones;
using Microfinanzas.API.Excepciones;
using Microfinanzas.API.Mapeadores;
using Microfinanzas.API.Constantes;

namespace Microfinanzas.API.Servicios.Transacciones
{
    public class TransaccionService : ITransaccionService
    {
        private readonly MicrofinanzasDbContext _context;
        private readonly IConfiguration _configuracion;

        public TransaccionService(MicrofinanzasDbContext context, IConfiguration configuracion)
        {
            _context = context;
            _configuracion = configuracion;
        }

        public async Task<RespuestaDto<PaginaDto<TransaccionDto>>> ObtenerPaginaAsync(
            int pagina = 1,
            int? tamanoPagina = null,
            string? terminoBusqueda = null,
            Guid? usuarioId = null,
            Guid? categoriaId = null,
            string? tipo = null,
            DateTime? fechaDesde = null,
            DateTime? fechaHasta = null)
        {
            IQueryable<TransaccionEntity> consulta = _context.Transacciones.AsNoTracking();

            if (usuarioId.HasValue)
                consulta = consulta.Where(x => x.UsuarioId == usuarioId.Value);

            if (categoriaId.HasValue)
                consulta = consulta.Where(x => x.CategoriaId == categoriaId.Value);

            if (tipo is not null && tipo is not ("Ingreso" or "Egreso"))
                throw new SolicitudInvalidaException("El tipo de filtro debe ser 'Ingreso' o 'Egreso'.");

            if (tipo is not null)
                consulta = consulta.Where(x => x.Categoria.Tipo == tipo);

            if (fechaDesde.HasValue && fechaHasta.HasValue && fechaDesde > fechaHasta)
                throw new SolicitudInvalidaException("La fecha inicial no puede ser mayor que la fecha final.");

            if (fechaDesde.HasValue)
                consulta = consulta.Where(x => x.FechaTransaccion >= fechaDesde.Value);

            if (fechaHasta.HasValue)
                consulta = consulta.Where(x => x.FechaTransaccion <= fechaHasta.Value);

            if (!string.IsNullOrWhiteSpace(terminoBusqueda))
            {
                var termino = terminoBusqueda.Trim().ToLowerInvariant();
                consulta = consulta.Where(x =>
                    x.Descripcion.ToLower().Contains(termino) ||
                    x.Categoria.Nombre.ToLower().Contains(termino));
            }

            var paginaDto = await Paginacion.LeerAsync(consulta, pagina, tamanoPagina, _configuracion, TransaccionMapeador.ListaEntidadAListaDto);
            return RespuestaDto<PaginaDto<TransaccionDto>>.Ok(paginaDto, MensajeRespuestaConstante.Listado);
        }

        private async Task<TransaccionEntity> BuscarPorIdAsync(Guid id)
        {
            var entidad = await _context.Transacciones.FindAsync(id);
            if (entidad is null)
                throw new NoEncontradoException(MensajeRespuestaConstante.NoEncontrado);

            return entidad;
        }

        public async Task<RespuestaDto<TransaccionDetalleDto>> ObtenerUnoAsync(Guid id)
        {
            var entidad = await BuscarPorIdAsync(id);
            return RespuestaDto<TransaccionDetalleDto>.Ok(TransaccionMapeador.EntidadADetalleDto(entidad), MensajeRespuestaConstante.Encontrado);
        }

        private async Task ValidarReferenciasAsync(Guid usuarioId, Guid categoriaId, DateTime fecha)
        {
            if (!await _context.Usuarios.AnyAsync(x => x.Id == usuarioId))
                throw new NoEncontradoException("El usuario especificado no existe.");

            if (!await _context.Categorias.AnyAsync(x => x.Id == categoriaId))
                throw new NoEncontradoException("La categoría especificada no existe.");

            if (fecha == default)
                throw new SolicitudInvalidaException("La fecha de la transacción es obligatoria.");
        }

        public async Task<RespuestaDto<TransaccionRespuestaAccionDto>> CrearAsync(CrearTransaccionDto dto)
        {
            await ValidarReferenciasAsync(dto.UsuarioId, dto.CategoriaId, dto.FechaTransaccion);

            var entidad = TransaccionMapeador.CrearDtoAEntidad(dto);
            _context.Transacciones.Add(entidad);
            await _context.SaveChangesAsync();

            return RespuestaDto<TransaccionRespuestaAccionDto>.Ok(
                TransaccionMapeador.EntidadARespuestaAccionDto(entidad),
                MensajeRespuestaConstante.Creado,
                CodigoEstadoHttpConstante.Creado);
        }

        public async Task<RespuestaDto<TransaccionRespuestaAccionDto>> EditarAsync(Guid id, EditarTransaccionDto dto)
        {
            var entidad = await BuscarPorIdAsync(id);
            await ValidarReferenciasAsync(dto.UsuarioId, dto.CategoriaId, dto.FechaTransaccion);

            TransaccionMapeador.EditarDtoAEntidad(dto, entidad);
            await _context.SaveChangesAsync();

            return RespuestaDto<TransaccionRespuestaAccionDto>.Ok(
                TransaccionMapeador.EntidadARespuestaAccionDto(entidad),
                MensajeRespuestaConstante.Editado);
        }

        public async Task<RespuestaDto<TransaccionRespuestaAccionDto>> EliminarAsync(Guid id)
        {
            var entidad = await BuscarPorIdAsync(id);

            _context.Transacciones.Remove(entidad);
            await _context.SaveChangesAsync();

            return RespuestaDto<TransaccionRespuestaAccionDto>.Ok(
                TransaccionMapeador.EntidadARespuestaAccionDto(entidad),
                MensajeRespuestaConstante.Eliminado);
        }

        public async Task<RespuestaDto<ResumenFinancieroDto>> ObtenerResumenAsync(Guid usuarioId)
        {
            if (!await _context.Usuarios.AnyAsync(x => x.Id == usuarioId))
                throw new NoEncontradoException("El usuario especificado no existe.");

            var movimientos = await _context.Transacciones
                .AsNoTracking()
                .Include(x => x.Categoria)
                .Where(x => x.UsuarioId == usuarioId)
                .ToListAsync();

            decimal totalIngresos = movimientos
                .Where(x => x.Categoria.Tipo == "Ingreso")
                .Sum(x => x.Monto);

            decimal totalEgresos = movimientos
                .Where(x => x.Categoria.Tipo == "Egreso")
                .Sum(x => x.Monto);

            decimal saldoNeto = totalIngresos - totalEgresos;
            decimal tasaAhorro = totalIngresos == 0
                ? 0
                : Math.Round(saldoNeto / totalIngresos * 100, 2);

            var desglose = movimientos
                .GroupBy(x => new { x.CategoriaId, x.Categoria.Nombre, x.Categoria.Tipo })
                .Select(grupo =>
                {
                    decimal sumaCategoria = grupo.Sum(x => x.Monto);
                    decimal baseTotal = grupo.Key.Tipo == "Ingreso" ? totalIngresos : totalEgresos;
                    decimal porcentaje = baseTotal == 0 ? 0 : Math.Round(sumaCategoria / baseTotal * 100, 2);

                    return new DesgloseCategoriaDto
                    {
                        CategoriaId = grupo.Key.CategoriaId,
                        Nombre = grupo.Key.Nombre,
                        Tipo = grupo.Key.Tipo,
                        Monto = sumaCategoria,
                        Porcentaje = porcentaje
                    };
                })
                .ToList();

            var resumen = new ResumenFinancieroDto
            {
                TotalIngresos = totalIngresos,
                TotalEgresos = totalEgresos,
                SaldoNeto = saldoNeto,
                TasaAhorro = tasaAhorro,
                Categorias = desglose
            };

            return RespuestaDto<ResumenFinancieroDto>.Ok(resumen, MensajeRespuestaConstante.Encontrado);
        }
    }
}
