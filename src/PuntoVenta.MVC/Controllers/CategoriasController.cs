using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Domain.Models;
using PuntoVenta.MVC.ViewModels;

namespace PuntoVenta.MVC.Controllers
{
    public class CategoriasController : Controller
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        // GET: Categorias
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categorias = await _categoriaService.ObtenerTodasAsync();
            return View(categorias);
        }

        // GET: Categorias/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new CategoriaViewModel());
        }

        // POST: Categorias/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoriaViewModel categoriaViewModel)
        {
            
            if (!ModelState.IsValid)
            {
                return View(categoriaViewModel);
            }

            try
            {
                var categoria = new Categoria
                {
                    Nombre = categoriaViewModel.Nombre,
                    Descripcion = categoriaViewModel.Descripcion
                };
                
                await _categoriaService.CrearAsync(categoria);
                TempData["Exito"] = "Categoría creada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(categoriaViewModel);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Ocurrió un error al guardar la categoría.");
                return View(categoriaViewModel);
            }
        }

        // GET: Categorias/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var categoria = await _categoriaService.ObtenerPorIdAsync(id);
            if (categoria is null)
            {
                return NotFound();
            }

            var categoriaViewModel = new CategoriaViewModel
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre,
                Descripcion = categoria.Descripcion
            };

            return View(categoriaViewModel);
        }

        // POST: Categorias/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoriaViewModel categoriaViewModel)
        {
            if (id != categoriaViewModel.Id)
            {
                return BadRequest();
            }

            ModelState.Remove(nameof(Categoria.Productos));

            if (!ModelState.IsValid)
            {
                return View(categoriaViewModel);
            }

            try
            {
                var categoria = new Categoria
                {
                    Id = categoriaViewModel.Id,
                    Nombre = categoriaViewModel.Nombre,
                    Descripcion = categoriaViewModel.Descripcion
                };

                await _categoriaService.ActualizarAsync(categoria);
                TempData["Exito"] = "Categoría actualizada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(categoriaViewModel);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(categoriaViewModel);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar la categoría.");
                return View(categoriaViewModel);
            }
        }

        // GET: Categorias/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var categoria = await _categoriaService.ObtenerPorIdAsync(id);
            if (categoria is null)
            {
                return NotFound();
            }

            return View(categoria);
        }

        // POST: Categorias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _categoriaService.EliminarAsync(id);
                TempData["Exito"] = "Categoría eliminada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "No se puede eliminar la categoría porque tiene registros asociados.";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Categorias/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var categoria = await _categoriaService.ObtenerPorIdAsync(id);
            if (categoria is null)
            {
                return NotFound();
            }

            return View(categoria);
        }
    }
}
