using System;

namespace Ejercicio1puntonet.Models
{
    public class Pais
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public DateTime FechaFundacion { get; set; }

        public int ConfederacionId { get; set; }
        public Confederacion? Confederacion { get; set; }

        public int DeporteId { get; set; }
        public Deporte? Deporte { get; set; }
    }
}