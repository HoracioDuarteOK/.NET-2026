using System;
using System.Collections.Generic;
using System.Linq;
using Ejercicio1puntonet.Data;
using Ejercicio1puntonet.Models;
using Microsoft.EntityFrameworkCore;

namespace Ejercicio1puntonet
{
    public class PaisNegocio
    {
        private readonly AppDbContext _context;

        public PaisNegocio(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Pais> Listar()
        {
            return _context.Paises
                .Include(p => p.Confederacion)
                .Include(p => p.Deporte)
                .OrderBy(p => p.Id)
                .ToList();
        }

        public (IEnumerable<Pais> items, int total) ListarPaginado(int page, int pageSize, string? search)
        {
            var query = _context.Paises
                .Include(p => p.Confederacion)
                .Include(p => p.Deporte)
                .AsQueryable();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.Nombre.Contains(search));
            }

            var total = query.Count();
            var items = query
                .OrderBy(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return (items, total);
        }

        public Pais? ObtenerPorId(int id)
        {
            return _context.Paises
                .Include(p => p.Confederacion)
                .Include(p => p.Deporte)
                .FirstOrDefault(p => p.Id == id);
        }

        public void Agregar(Pais pais)
        {
            if (string.IsNullOrWhiteSpace(pais.Nombre))
                throw new Exception("El nombre es obligatorio");

            if (pais.FechaFundacion > DateTime.Now)
                throw new Exception("Fecha inválida");

            if (!_context.Confederaciones.Any(c => c.Id == pais.ConfederacionId))
                throw new Exception("Confederación inválida");

            if (!_context.Deportes.Any(d => d.Id == pais.DeporteId))
                throw new Exception("Deporte inválido");

            if (_context.Paises.Any(p => p.Nombre.ToLower() == pais.Nombre.ToLower()))
                throw new Exception("Ya existe un país con ese nombre");

            _context.Paises.Add(pais);
            _context.SaveChanges();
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

            if (!_context.Confederaciones.Any(c => c.Id == pais.ConfederacionId))
                throw new Exception("Confederación inválida");

            if (!_context.Deportes.Any(d => d.Id == pais.DeporteId))
                throw new Exception("Deporte inválido");

            if (_context.Paises.Any(p => p.Id != pais.Id && p.Nombre.ToLower() == pais.Nombre.ToLower()))
                throw new Exception("Ya existe otro país con ese nombre");

            existente.Nombre = pais.Nombre;
            existente.FechaFundacion = pais.FechaFundacion;
            existente.ConfederacionId = pais.ConfederacionId;
            existente.DeporteId = pais.DeporteId;
            _context.SaveChanges();
        }

        public void Eliminar(int id)
        {
            var existente = ObtenerPorId(id);
            if (existente == null)
                throw new Exception("País no encontrado");

            // Regla de negocio: no permitir eliminar países fundados antes de 1950
            if (existente.FechaFundacion.Year < 1950)
                throw new Exception("No se puede eliminar un país fundado antes de 1950");

            _context.Paises.Remove(existente);
            _context.SaveChanges();
        }

        public IEnumerable<Confederacion> ObtenerConfederaciones()
        {
            return _context.Confederaciones.OrderBy(c => c.Nombre).ToList();
        }

        public IEnumerable<Deporte> ObtenerDeportes()
        {
            return _context.Deportes.OrderBy(d => d.Nombre).ToList();
        }
    }
}
