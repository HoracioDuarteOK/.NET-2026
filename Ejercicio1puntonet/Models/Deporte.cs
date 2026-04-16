namespace Ejercicio1puntonet.Models
{
    public class Deporte
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public ICollection<Pais> Paises { get; set; } = new List<Pais>();
    }
}