
using Microfinanzas.API.Entidades;
using Microfinanzas.API.Dtos.Usuarios;

namespace Microfinanzas.API.Mapeadores
{
    public static class UsuarioMapeador
    {
        public static UsuarioDto ToDto(UsuarioEntity entidad)
        {
            return new UsuarioDto
            {
                Id = entidad.Id,
                Nombres = entidad.Nombres,
                Apellidos = entidad.Apellidos,
                DNI = entidad.DNI,
                Correo = entidad.Correo,
                MetaIngresoMensual = entidad.MetaIngresoMensual,
                FechaCreacion = entidad.FechaCreacion,
                FechaActualizacion = entidad.FechaActualizacion
            };
        }

        public static UsuarioEntity ToEntity(CrearUsuarioDto dto)
        {
            return new UsuarioEntity
            {
                Id = Guid.NewGuid(),
                Nombres = dto.Nombres,
                Apellidos = dto.Apellidos,
                DNI = dto.DNI,
                Correo = dto.Correo,
                MetaIngresoMensual = dto.MetaIngresoMensual,
                FechaCreacion = DateTime.UtcNow
            };
        }

        public static void Actualizar(
            UsuarioEntity entidad, EditarUsuarioDto dto)
        {
            entidad.Nombres = dto.Nombres;
            entidad.Apellidos = dto.Apellidos;
            entidad.DNI = dto.DNI;
            entidad.Correo = dto.Correo;
            entidad.MetaIngresoMensual = dto.MetaIngresoMensual;
            entidad.FechaActualizacion = DateTime.UtcNow;
        }
    }
}
