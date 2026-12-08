using Microsoft.EntityFrameworkCore;
using Microfinanzas.API.Entidades;
using Microfinanzas.API.Dtos.Comun;
using Microfinanzas.API.Excepciones;

namespace Microfinanzas.API.Servicios
{
    public static class Paginacion
    {
        public static async Task<PaginaDto<TDto>> LeerAsync<TEntidad, TDto>(
            IQueryable<TEntidad> consulta,
            int pagina,
            int? tamanoPagina,
            IConfiguration configuracion,
            Func<IEnumerable<TEntidad>, List<TDto>> mapear) where TEntidad : EntidadBase
        {
            int tamano = tamanoPagina ?? configuracion.GetValue<int>("TamanoPagina", 10);
            int limite = configuracion.GetValue<int>("LimiteTamanoPagina", 100);

            if (pagina < 1 || tamano < 1 || tamano > limite || (long)(pagina - 1) * tamano > int.MaxValue)
            {
                throw new SolicitudInvalidaException("Parámetros de paginación inválidos.");
            }

            int total = await consulta.CountAsync();
            int totalPaginas = (int)Math.Ceiling((double)total / tamano);
            var elementos = await consulta
                .OrderBy(x => x.Id)
                .Skip((pagina - 1) * tamano)
                .Take(tamano)
                .ToListAsync();

            return new PaginaDto<TDto>
            {
                
                PaginaActual = pagina,
                TamañoPagina = tamano,
                TotalElementos = total,
                TotalPaginas = totalPaginas,
                TienePaginaSiguiente = pagina < totalPaginas,
                TienePaginaAnterior = pagina > 1,
                Elementos = mapear(elementos)
            };
        }
    }
}
