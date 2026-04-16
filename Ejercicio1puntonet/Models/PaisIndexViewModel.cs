using System.Collections.Generic;

namespace Ejercicio1puntonet.Models
{
    public class PaisIndexViewModel
    {
        public IEnumerable<Pais> Paises { get; set; } = Enumerable.Empty<Pais>();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public string? Search { get; set; }
    }
}
