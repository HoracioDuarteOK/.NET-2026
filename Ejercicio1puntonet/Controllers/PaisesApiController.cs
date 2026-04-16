using Ejercicio1puntonet.Data;
using Ejercicio1puntonet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ejercicio1puntonet.Controllers
{
    [ApiController]
    [Route("api/paises")]
    public class PaisesApiController : ControllerBase
    {
        private sealed class PaisResponse
        {
            public int Id { get; set; }
            public string Nombre { get; set; } = string.Empty;
            public DateTime FechaFundacion { get; set; }
            public int ConfederacionId { get; set; }
            public string Confederacion { get; set; } = string.Empty;
            public int DeporteId { get; set; }
            public string Deporte { get; set; } = string.Empty;
        }

        private readonly AppDbContext _context;

        public PaisesApiController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] string? search = null)
        {
            var query = _context.Paises.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Nombre.Contains(search));
            }

            var items = query
                .OrderBy(p => p.Id)
                .Select(p => new PaisResponse
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    FechaFundacion = p.FechaFundacion,
                    ConfederacionId = p.ConfederacionId,
                    Confederacion = p.Confederacion != null ? p.Confederacion.Nombre : string.Empty,
                    DeporteId = p.DeporteId,
                    Deporte = p.Deporte != null ? p.Deporte.Nombre : string.Empty
                })
                .ToList();

            return Ok(items);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var pais = _context.Paises
                .FirstOrDefault(p => p.Id == id);

            if (pais == null)
            {
                return NotFound(new { message = "Pais no encontrado." });
            }

            var response = new PaisResponse
            {
                Id = pais.Id,
                Nombre = pais.Nombre,
                FechaFundacion = pais.FechaFundacion,
                ConfederacionId = pais.ConfederacionId,
                Confederacion = _context.Confederaciones
                    .Where(c => c.Id == pais.ConfederacionId)
                    .Select(c => c.Nombre)
                    .FirstOrDefault() ?? string.Empty,
                DeporteId = pais.DeporteId,
                Deporte = _context.Deportes
                    .Where(d => d.Id == pais.DeporteId)
                    .Select(d => d.Nombre)
                    .FirstOrDefault() ?? string.Empty
            };

            return Ok(response);
        }

        [HttpPost]
        public IActionResult Create([FromBody] PaisUpsertRequest request)
        {
            if (request.FechaFundacion > DateTime.Now)
            {
                return BadRequest(new { message = "La fecha de fundacion no puede ser futura." });
            }

            if (!_context.Confederaciones.Any(c => c.Id == request.ConfederacionId))
            {
                return BadRequest(new { message = "La confederacion indicada no existe." });
            }

            if (!_context.Deportes.Any(d => d.Id == request.DeporteId))
            {
                return BadRequest(new { message = "El deporte indicado no existe." });
            }

            var nombreNormalizado = request.Nombre.Trim().ToLower();
            if (_context.Paises.Any(p => p.Nombre.ToLower() == nombreNormalizado))
            {
                return Conflict(new { message = "Ya existe un pais con ese nombre." });
            }

            var pais = new Pais
            {
                Nombre = request.Nombre.Trim(),
                FechaFundacion = request.FechaFundacion,
                ConfederacionId = request.ConfederacionId,
                DeporteId = request.DeporteId
            };

            _context.Paises.Add(pais);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetById), new { id = pais.Id }, null);
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] PaisUpsertRequest request)
        {
            var existente = _context.Paises.FirstOrDefault(p => p.Id == id);
            if (existente == null)
            {
                return NotFound(new { message = "Pais no encontrado." });
            }

            if (request.FechaFundacion > DateTime.Now)
            {
                return BadRequest(new { message = "La fecha de fundacion no puede ser futura." });
            }

            if (!_context.Confederaciones.Any(c => c.Id == request.ConfederacionId))
            {
                return BadRequest(new { message = "La confederacion indicada no existe." });
            }

            if (!_context.Deportes.Any(d => d.Id == request.DeporteId))
            {
                return BadRequest(new { message = "El deporte indicado no existe." });
            }

            var nombreNormalizado = request.Nombre.Trim().ToLower();
            if (_context.Paises.Any(p => p.Id != id && p.Nombre.ToLower() == nombreNormalizado))
            {
                return Conflict(new { message = "Ya existe otro pais con ese nombre." });
            }

            existente.Nombre = request.Nombre.Trim();
            existente.FechaFundacion = request.FechaFundacion;
            existente.ConfederacionId = request.ConfederacionId;
            existente.DeporteId = request.DeporteId;
            _context.SaveChanges();

            return Ok(new { message = "Pais actualizado correctamente." });
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var existente = _context.Paises.FirstOrDefault(p => p.Id == id);
            if (existente == null)
            {
                return NotFound(new { message = "Pais no encontrado." });
            }

            if (existente.FechaFundacion.Year < 1950)
            {
                return Conflict(new { message = "No se puede eliminar un pais fundado antes de 1950." });
            }

            _context.Paises.Remove(existente);
            _context.SaveChanges();

            return NoContent();
        }
    }
}
