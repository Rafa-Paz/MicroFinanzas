
using Microfinanzas.API.Entidades;
using Microfinanzas.API.Dtos.Categorias;

namespace Microfinanzas.API.Mapeadores
{
    public static class CategoriaMapeador
    {
        public static CategoriaDto ToDto(CategoriaEntity entidad)
        {
            return new CategoriaDto
            {
                Id = entidad.Id,
                Nombre = entidad.Nombre,
                Tipo = entidad.Tipo,
                Descripcion = entidad.Descripcion,
                FechaCreacion = entidad.FechaCreacion,
                FechaActualizacion = entidad.FechaActualizacion
            };
        }

        public static CategoriaEntity ToEntity(CrearCategoriaDto dto)
        {
            return new CategoriaEntity
            {
                Id = Guid.NewGuid(),
                Nombre = dto.Nombre,
                Tipo = dto.Tipo,
                Descripcion = dto.Descripcion,
                FechaCreacion = DateTime.UtcNow
            };
        }

        public static void Actualizar(
            CategoriaEntity entidad, EditarCategoriaDto dto)
        {
            entidad.Nombre = dto.Nombre;
            entidad.Tipo = dto.Tipo;
            entidad.Descripcion = dto.Descripcion;
            entidad.FechaActualizacion = DateTime.UtcNow;
        }
    }
}
