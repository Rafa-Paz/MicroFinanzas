using Microfinanzas.API.Entidades;
using Microfinanzas.API.Dtos.Prestamos;

namespace Microfinanzas.API.Mapeadores
{
    public static class PrestamoMapeador
    {
        public static PrestamoDetalleDto EntidadADetalleDto(PrestamoEntity entidad)
        {
            return new PrestamoDetalleDto
            {
                Id = entidad.Id,
                UsuarioId = entidad.UsuarioId,
                MontoPrincipal = entidad.MontoPrincipal,
                TasaInteresAnual = entidad.TasaInteresAnual,
                PlazoMeses = entidad.PlazoMeses,
                TipoInteres = entidad.TipoInteres,
                Estado = entidad.Estado,
                FechaInicio = entidad.FechaInicio,
                FechaCreacion = entidad.FechaCreacion,
                FechaActualizacion = entidad.FechaActualizacion
            };
        }

        public static PrestamoEntity CrearDtoAEntidad(CrearPrestamoDto dto)
        {
            return new PrestamoEntity
            {
                Id = Guid.NewGuid(),
                FechaCreacion = DateTime.UtcNow,
                UsuarioId = dto.UsuarioId,
                MontoPrincipal = dto.MontoPrincipal,
                TasaInteresAnual = dto.TasaInteresAnual,
                PlazoMeses = dto.PlazoMeses,
                TipoInteres = dto.TipoInteres,
                Estado = dto.Estado,
                FechaInicio = dto.FechaInicio
            };
        }

        public static void EditarDtoAEntidad(EditarPrestamoDto dto, PrestamoEntity entidad)
        {
            entidad.UsuarioId = dto.UsuarioId;
            entidad.MontoPrincipal = dto.MontoPrincipal;
            entidad.TasaInteresAnual = dto.TasaInteresAnual;
            entidad.PlazoMeses = dto.PlazoMeses;
            entidad.TipoInteres = dto.TipoInteres;
            entidad.Estado = dto.Estado;
            entidad.FechaInicio = dto.FechaInicio;
            entidad.FechaActualizacion = DateTime.UtcNow;
        }

        public static PrestamoRespuestaAccionDto EntidadARespuestaAccionDto(PrestamoEntity entidad)
        {
            return new PrestamoRespuestaAccionDto { Id = entidad.Id };
        }

        public static List<PrestamoDto> ListaEntidadAListaDto(IEnumerable<PrestamoEntity> entidades)
        {
            return entidades.Select(entidad => new PrestamoDto
            {
                Id = entidad.Id,
                UsuarioId = entidad.UsuarioId,
                MontoPrincipal = entidad.MontoPrincipal,
                TasaInteresAnual = entidad.TasaInteresAnual,
                PlazoMeses = entidad.PlazoMeses,
                TipoInteres = entidad.TipoInteres,
                Estado = entidad.Estado,
                FechaInicio = entidad.FechaInicio
            }).ToList();
        }
    }
}
