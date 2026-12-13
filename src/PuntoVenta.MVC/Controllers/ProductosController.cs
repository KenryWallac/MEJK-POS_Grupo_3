using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Domain.Models;
using PuntoVenta.MVC.ViewModels;

namespace PuntoVenta.MVC.Controllers
{
    public class ProductosController : Controller
    {
        private readonly IProductoService _productoService;
        private readonly ICategoriaService _categoriaService;

        public ProductosController(
            IProductoService productoService,
            ICategoriaService categoriaService)
        {
            _productoService = productoService;
            _categoriaService = categoriaService;
        }

        // GET: Productos
        [HttpGet]
        public async Task<IActionResult> Index(string? buscarNombre)
        {
            ViewBag.BuscarNombre = buscarNombre;
            var productos = await _productoService.ObtenerTodosAsync(buscarNombre);
            return View(productos);
        }

        // GET: Productos/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var producto = await _productoService.ObtenerPorIdAsync(id);
            if (producto is null)
            {
                return NotFound();
            }

            return View(producto);
        }

        // GET: Productos/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await CargarCategoriasAsync();
            return View(new ProductoViewModel());
        }

        // POST: Productos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductoViewModel productoViewModel)
        {

            if (!ModelState.IsValid)
            {
                await CargarCategoriasAsync(productoViewModel.CategoriaId);
                return View(productoViewModel);
            }

            try
            {
                var producto = new Producto
                {
                    Nombre = productoViewModel.Nombre,
                    Precio = productoViewModel.Precio,
                    Stock = productoViewModel.Stock,
                    CategoriaId = productoViewModel.CategoriaId
                };

                await _productoService.CrearAsync(producto);
                TempData["Exito"] = "Producto creado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Ocurrió un error al guardar el producto.");
            }

            await CargarCategoriasAsync(productoViewModel.CategoriaId);
            return View(productoViewModel);
        }

        // GET: Productos/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var producto = await _productoService.ObtenerPorIdAsync(id);
            if (producto is null)
            {
                return NotFound();
            }

            var productoViewModel = new ProductoViewModel
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Precio = producto.Precio,
                Stock = producto.Stock,
                CategoriaId = producto.CategoriaId
            };

            await CargarCategoriasAsync(productoViewModel.CategoriaId);
            return View(productoViewModel);
        }

        // POST: Productos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductoViewModel productoViewModel)
        {
            if (id != productoViewModel.Id)
            {
                return BadRequest();
            }
                        
            if (!ModelState.IsValid)
            {
                await CargarCategoriasAsync(productoViewModel.CategoriaId);
                return View(productoViewModel);
            }

            try
            {
                var producto = new Producto
                {
                    Id = productoViewModel.Id,
                    Nombre = productoViewModel.Nombre,
                    Precio = productoViewModel.Precio,
                    Stock = productoViewModel.Stock,
                    CategoriaId = productoViewModel.CategoriaId
                };

                await _productoService.ActualizarAsync(producto);
                TempData["Exito"] = "Producto actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar el producto.");
            }

            await CargarCategoriasAsync(productoViewModel.CategoriaId);
            return View(productoViewModel);
        }

        // GET: Productos/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var producto = await _productoService.ObtenerPorIdAsync(id);
            if (producto is null)
            {
                return NotFound();
            }

            return View(producto);
        }

        // POST: Productos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _productoService.EliminarAsync(id);
                TempData["Exito"] = "Producto eliminado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "No se puede eliminar el producto porque ya aparece en una venta.";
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

        private async Task CargarCategoriasAsync(int? categoriaSeleccionada = null)
        {
            var categorias = await _categoriaService.ObtenerTodasAsync();
            ViewBag.Categorias = new SelectList(
                categorias,
                nameof(Categoria.Id),
                nameof(Categoria.Nombre),
                categoriaSeleccionada);
        }
    }
}
