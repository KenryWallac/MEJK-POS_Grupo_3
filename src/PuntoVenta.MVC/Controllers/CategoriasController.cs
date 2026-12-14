using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Domain.Models;
using PuntoVenta.MVC.Models;
namespace PuntoVenta.MVC.Controllers;
public class CategoriasController(ICategoriaService categorias, IProductoService productos) : Controller
{
    // Cuenta productos por CategoriaId, no unidades de stock.
    public async Task<IActionResult> Index()
    {
        ViewBag.Conteos = (await productos.ObtenerTodosAsync()).GroupBy(p => p.CategoriaId).ToDictionary(g => g.Key, g => g.Count());
        return View((await categorias.ObtenerTodasAsync()).OrderBy(c => c.Nombre).ToList());
    }
    public IActionResult Create()
    {
        return View(new CategoriaForm());
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoriaForm model)
    {
        if (ModelState.IsValid)
        {
            // Comprobar que no exista otra categoría con el mismo nombre.
            var lista = await categorias.ObtenerTodasAsync();
            if (lista.Any(c => string.Equals(c.Nombre.Trim(), model.Nombre.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError(nameof(model.Nombre), "Ya existe una categoría con ese nombre.");
                return View(model);
            }
            try
            {
                await categorias.CrearAsync(new Categoria { Nombre = model.Nombre, Descripcion = model.Descripcion ?? "" });
                TempData["Mensaje"] = "Categoría creada correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex) { ModelState.AddModelError("", ex.Message); }
            catch (InvalidOperationException ex) { ModelState.AddModelError("", ex.Message); }
            catch (DbUpdateException) { ModelState.AddModelError("", "No se pudo guardar la categoría. Revise los datos."); }
        }
        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        if (id <= 0) return NotFound();
        var categoria = await categorias.ObtenerPorIdAsync(id);
        if (categoria == null) return NotFound();
        ViewBag.Cantidad = (await productos.ObtenerTodosAsync()).Count(p => p.CategoriaId == id);
        return View(categoria);
    }
    // Reutiliza la vista Create; el Id distingue creación de edición.
    public async Task<IActionResult> Edit(int id)
    {
        if (id <= 0) return NotFound();
        var c = await categorias.ObtenerPorIdAsync(id);
        if (c == null) return NotFound();
        return View("Create", new CategoriaForm { Id = c.Id, Nombre = c.Nombre, Descripcion = c.Descripcion });
    }
    [HttpPost, ValidateAntiForgeryToken]
    // El nombre puede conservarse al editar; excluir la propia categoría al buscar duplicados.
    public async Task<IActionResult> Edit(int id, CategoriaForm model)
    {
        if (id <= 0 || id != model.Id) return BadRequest();
        if (await categorias.ObtenerPorIdAsync(id) == null) return NotFound();
        if (ModelState.IsValid)
        {
            var lista = await categorias.ObtenerTodasAsync();
            if (lista.Any(c => c.Id != id && string.Equals(c.Nombre.Trim(), model.Nombre.Trim(), StringComparison.OrdinalIgnoreCase)))
                ModelState.AddModelError(nameof(model.Nombre), "Ya existe una categoría con ese nombre.");
            else
            {
                try
                {
                    await categorias.ActualizarAsync(new Categoria { Id = id, Nombre = model.Nombre, Descripcion = model.Descripcion ?? "" });
                    TempData["Mensaje"] = "Categoría actualizada correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (ArgumentException ex) { ModelState.AddModelError("", ex.Message); }
                catch (InvalidOperationException ex) { ModelState.AddModelError("", ex.Message); }
                catch (DbUpdateException) { ModelState.AddModelError("", "No se pudo actualizar la categoría."); }
            }
        }
        return View("Create", model);
    }
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0) return NotFound();
        var c = await categorias.ObtenerPorIdAsync(id);
        if (c == null) return NotFound();
        ViewBag.Cantidad = (await productos.ObtenerTodosAsync()).Count(p => p.CategoriaId == id);
        return View(c);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    // Comprobar asociaciones también en POST, aunque la vista oculte el botón.
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (id <= 0) return NotFound();
        // No eliminar categorías que todavía tienen productos.
        if ((await productos.ObtenerTodosAsync()).Any(p => p.CategoriaId == id))
            TempData["Error"] = "No se puede eliminar una categoría que tiene productos asociados.";
        else
        {
            try { await categorias.EliminarAsync(id); TempData["Mensaje"] = "Categoría eliminada correctamente."; }
            catch (InvalidOperationException ex) { TempData["Error"] = ex.Message; }
            catch (DbUpdateException) { TempData["Error"] = "No se pudo eliminar la categoría porque tiene registros asociados."; }
        }
        return RedirectToAction(nameof(Index));
    }
}
