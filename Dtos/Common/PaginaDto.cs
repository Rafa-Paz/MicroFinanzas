namespace Microfinanzas.API.Dtos.Comun
{
    public class PaginaDto<T>
    {
        public int PaginaActual { get; set; }

        public bool TienePaginaSiguiente { get; set; }

        public bool TienePaginaAnterior { get; set; }

        public int TamañoPagina { get; set; }

        public int TotalElementos { get; set; }

        public int TotalPaginas { get; set; }

        public List<T> Elementos { get; set; } = new();
    }
}
