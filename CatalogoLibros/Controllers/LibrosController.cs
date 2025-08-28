using CatalogoLibros.Data;
using CatalogoLibros.Models;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoLibros.Controllers
{
    public class LibrosController : Controller
    {
        private readonly RepositorioLibros _repositorio;

        public LibrosController()
        {
            _repositorio = new RepositorioLibros();
        }

        // GET: Libros
        public IActionResult Index()
        {
            var libros = _repositorio.ObtenerTodos();
            return View(libros);
        }

        // GET: Libros/Details/5
        public IActionResult Details(string id)
        {
            var libro = _repositorio.ObtenerPorId(id);
            if (libro == null) return NotFound();
            return View(libro);
        }

        // GET: Libros/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Libros/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Libro libro)
        {
            if (ModelState.IsValid)
            {
                _repositorio.Agregar(libro);
                return RedirectToAction(nameof(Index));
            }
            return View(libro);
        }

        // GET: Libros/Edit/5
        public IActionResult Edit(string id)
        {
            var libro = _repositorio.ObtenerPorId(id);
            if (libro == null) return NotFound();
            return View(libro);
        }

        // POST: Libros/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Libro libro)
        {
            if (ModelState.IsValid)
            {
                _repositorio.Actualizar(libro);
                return RedirectToAction(nameof(Index));
            }
            return View(libro);
        }

        // GET: Libros/Delete/5
        public IActionResult Delete(string id)
        {
            var libro = _repositorio.ObtenerPorId(id);
            if (libro == null) return NotFound();
            return View(libro);
        }

        // POST: Libros/DeleteConfirmed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(string id)
        {
            _repositorio.Eliminar(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
