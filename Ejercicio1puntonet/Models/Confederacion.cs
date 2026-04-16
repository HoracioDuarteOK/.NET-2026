namespace Ejercicio1puntonet.Models
{
    public class Confederacion
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public ICollection<Pais> Paises { get; set; } = new List<Pais>();
    }
}