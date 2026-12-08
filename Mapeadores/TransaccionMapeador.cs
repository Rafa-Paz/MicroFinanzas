using Microfinanzas.API.Entidades;
using Microfinanzas.API.Dtos.Transacciones;

namespace Microfinanzas.API.Mapeadores
{
    public static class TransaccionMapeador
    {
        public static TransaccionDetalleDto EntidadADetalleDto(TransaccionEntity entidad)
        {
            return new TransaccionDetalleDto
            {
                Id = entidad.Id,
                UsuarioId = entidad.UsuarioId,
                CategoriaId = entidad.CategoriaId,
                Monto = entidad.Monto,
                Descripcion = entidad.Descripcion,
                FechaTransaccion = entidad.FechaTransaccion,
                FechaCreacion = entidad.FechaCreacion,
                FechaActualizacion = entidad.FechaActualizacion
            };
        }

        public static TransaccionEntity CrearDtoAEntidad(CrearTransaccionDto dto)
        {
            return new TransaccionEntity
            {
                Id = Guid.NewGuid(),
                FechaCreacion = DateTime.UtcNow,
                UsuarioId = dto.UsuarioId,
                CategoriaId = dto.CategoriaId,
                Monto = dto.Monto,
                Descripcion = dto.Descripcion,
                FechaTransaccion = dto.FechaTransaccion
            };
        }

        public static void EditarDtoAEntidad(EditarTransaccionDto dto, TransaccionEntity entidad)
        {
            entidad.UsuarioId = dto.UsuarioId;
            entidad.CategoriaId = dto.CategoriaId;
            entidad.Monto = dto.Monto;
            entidad.Descripcion = dto.Descripcion;
            entidad.FechaTransaccion = dto.FechaTransaccion;
            entidad.FechaActualizacion = DateTime.UtcNow;
        }

        public static TransaccionRespuestaAccionDto EntidadARespuestaAccionDto(TransaccionEntity entidad)
        {
            return new TransaccionRespuestaAccionDto { Id = entidad.Id };
        }

        public static List<TransaccionDto> ListaEntidadAListaDto(IEnumerable<TransaccionEntity> entidades)
        {
            return entidades.Select(entidad => new TransaccionDto
            {
                Id = entidad.Id,
                UsuarioId = entidad.UsuarioId,
                CategoriaId = entidad.CategoriaId,
                Monto = entidad.Monto,
                Descripcion = entidad.Descripcion,
                FechaTransaccion = entidad.FechaTransaccion
            }).ToList();
        }
    }
}
