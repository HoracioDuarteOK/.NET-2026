using Microsoft.AspNetCore.Mvc;
using Ejercicio1puntonet;
using Ejercicio1puntonet.Models;

namespace Ejercicio1puntonet.Controllers
{
    public class PaisController : Controller
    {
        private readonly PaisNegocio negocio;

        public PaisController(PaisNegocio negocio)
        {
            this.negocio = negocio;
        }

        public IActionResult Index(int page = 1, int pageSize = 5, string? search = null)
        {
            var result = negocio.ListarPaginado(page, pageSize, search);
            var model = new PaisIndexViewModel
            {
                Paises = result.items,
                Page = page,
                PageSize = pageSize,
                TotalItems = result.total,
                Search = search
            };

            return View(model);
        }

        public IActionResult Create()
        {
            ViewBag.Confederaciones = negocio.ObtenerConfederaciones();
            ViewBag.Deportes = negocio.ObtenerDeportes();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Pais pais)
        {
            try
            {
                negocio.Agregar(pais);
                return RedirectToAction("Index");
            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.Confederaciones = negocio.ObtenerConfederaciones();
                ViewBag.Deportes = negocio.ObtenerDeportes();
                return View(pais);
            }
        }

        public IActionResult Edit(int id)
        {
            var pais = negocio.ObtenerPorId(id);
            if (pais == null) return NotFound();

            ViewBag.Confederaciones = negocio.ObtenerConfederaciones();
            ViewBag.Deportes = negocio.ObtenerDeportes();
            return View(pais);
        }

        [HttpPost]
        public IActionResult Edit(Pais pais)
        {
            try
            {
                negocio.Actualizar(pais);
                return RedirectToAction("Index");
            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                ViewBag.Confederaciones = negocio.ObtenerConfederaciones();
                ViewBag.Deportes = negocio.ObtenerDeportes();
                return View(pais);
            }
        }

        public IActionResult Delete(int id)
        {
            var pais = negocio.ObtenerPorId(id);
            if (pais == null) return NotFound();
            return View(pais);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                negocio.Eliminar(id);
                return RedirectToAction("Index");
            }
            catch (System.Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public IActionResult Buscar(string nombre)
        {
            return RedirectToAction("Index", new { search = nombre });
        }
    }
}