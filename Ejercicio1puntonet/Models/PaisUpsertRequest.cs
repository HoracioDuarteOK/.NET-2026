using System.ComponentModel.DataAnnotations;

namespace Ejercicio1puntonet.Models
{
    public class PaisUpsertRequest
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de fundacion es obligatoria.")]
        public DateTime FechaFundacion { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una confederacion valida.")]
        public int ConfederacionId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un deporte valido.")]
        public int DeporteId { get; set; }
    }
}
