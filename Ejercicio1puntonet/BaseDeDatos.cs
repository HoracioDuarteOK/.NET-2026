using System.Collections.Generic;
using Ejercicio1puntonet.Models;

namespace Ejercicio1puntonet
{
    public static class BaseDeDatos
    {
        public static List<Pais> Paises = new List<Pais>();
        public static List<Confederacion> Confederaciones = new List<Confederacion>()
        {
            new Confederacion { Id = 1, Nombre = "UEFA" },
            new Confederacion { Id = 2, Nombre = "CONMEBOL" },
            new Confederacion { Id = 3, Nombre = "CONCACAF" }
        };
        public static List<Deporte> Deportes = new List<Deporte>()
        {
            new Deporte { Id = 1, Nombre = "Fútbol" },
            new Deporte { Id = 2, Nombre = "Básquet" },
            new Deporte { Id = 3, Nombre = "Rugby" }
        };

        static BaseDeDatos()
        {
            // datos de ejemplo
            if (!Paises.Any())
            {
                Paises.Add(new Pais { Id = 1, Nombre = "Argentina", FechaFundacion = new System.DateTime(1816, 7, 9), ConfederacionId = 2, DeporteId = 1, Confederacion = Confederaciones.FirstOrDefault(c => c.Id == 2), Deporte = Deportes.FirstOrDefault(d => d.Id == 1) });
                Paises.Add(new Pais { Id = 2, Nombre = "España", FechaFundacion = new System.DateTime(1479, 1, 1), ConfederacionId = 1, DeporteId = 1, Confederacion = Confederaciones.FirstOrDefault(c => c.Id == 1), Deporte = Deportes.FirstOrDefault(d => d.Id == 1) });
                Paises.Add(new Pais { Id = 3, Nombre = "México", FechaFundacion = new System.DateTime(1821, 9, 27), ConfederacionId = 3, DeporteId = 1, Confederacion = Confederaciones.FirstOrDefault(c => c.Id == 3), Deporte = Deportes.FirstOrDefault(d => d.Id == 1) });
            }
        }
    }
}