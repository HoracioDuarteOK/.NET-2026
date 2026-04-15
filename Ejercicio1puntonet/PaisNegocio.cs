using System;
using System.Collections.Generic;
using System.Linq;
using Ejercicio1puntonet.Models;

namespace Ejercicio1puntonet
{
    public class PaisNegocio
    {
        public IEnumerable<Pais> Listar()
        {
            return BaseDeDatos.Paises;
        }

        public (IEnumerable<Pais> items, int total) ListarPaginado(int page, int pageSize, string search)
        {
            var query = BaseDeDatos.Paises.AsQueryable();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.Nombre != null && p.Nombre.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            var total = query.Count();
            var items = query
                .OrderBy(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return (items, total);
        }

        public Pais ObtenerPorId(int id)
        {
            return BaseDeDatos.Paises.FirstOrDefault(p => p.Id == id);
        }

        public void Agregar(Pais pais)
        {
            if (string.IsNullOrWhiteSpace(pais.Nombre))
                throw new Exception("El nombre es obligatorio");

            if (pais.FechaFundacion > DateTime.Now)
                throw new Exception("Fecha inválida");

            if (!BaseDeDatos.Confederaciones.Any(c => c.Id == pais.ConfederacionId))
                throw new Exception("Confederación inválida");

            if (!BaseDeDatos.Deportes.Any(d => d.Id == pais.DeporteId))
                throw new Exception("Deporte inválido");

            if (BaseDeDatos.Paises.Any(p => string.Equals(p.Nombre, pais.Nombre, StringComparison.OrdinalIgnoreCase)))
                throw new Exception("Ya existe un país con ese nombre");

            // asignar Id incremental
            pais.Id = BaseDeDatos.Paises.Any() ? BaseDeDatos.Paises.Max(p => p.Id) + 1 : 1;
            // establecer referencias
            pais.Confederacion = BaseDeDatos.Confederaciones.FirstOrDefault(c => c.Id == pais.ConfederacionId);
            pais.Deporte = BaseDeDatos.Deportes.FirstOrDefault(d => d.Id == pais.DeporteId);

            BaseDeDatos.Paises.Add(pais);
        }

        public void Actualizar(Pais pais)
        {
            var existente = ObtenerPorId(pais.Id);
            if (existente == null)
                throw new Exception("País no encontrado");

            if (string.IsNullOrWhiteSpace(pais.Nombre))
                throw new Exception("El nombre es obligatorio");

            if (pais.FechaFundacion > DateTime.Now)
                throw new Exception("Fecha inválida");

            if (!BaseDeDatos.Confederaciones.Any(c => c.Id == pais.ConfederacionId))
                throw new Exception("Confederación inválida");

            if (!BaseDeDatos.Deportes.Any(d => d.Id == pais.DeporteId))
                throw new Exception("Deporte inválido");

            if (BaseDeDatos.Paises.Any(p => p.Id != pais.Id && string.Equals(p.Nombre, pais.Nombre, StringComparison.OrdinalIgnoreCase)))
                throw new Exception("Ya existe otro país con ese nombre");

            existente.Nombre = pais.Nombre;
            existente.FechaFundacion = pais.FechaFundacion;
            existente.ConfederacionId = pais.ConfederacionId;
            existente.DeporteId = pais.DeporteId;
            existente.Confederacion = BaseDeDatos.Confederaciones.FirstOrDefault(c => c.Id == pais.ConfederacionId);
            existente.Deporte = BaseDeDatos.Deportes.FirstOrDefault(d => d.Id == pais.DeporteId);
        }

        public void Eliminar(int id)
        {
            var existente = ObtenerPorId(id);
            if (existente == null)
                throw new Exception("País no encontrado");

            // Regla de negocio: no permitir eliminar países fundados antes de 1950
            if (existente.FechaFundacion.Year < 1950)
                throw new Exception("No se puede eliminar un país fundado antes de 1950");

            BaseDeDatos.Paises.Remove(existente);
        }
    }
}
