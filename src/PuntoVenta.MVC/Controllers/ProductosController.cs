using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Domain.Models;
using PuntoVenta.MVC.Models;
namespace PuntoVenta.MVC.Controllers;
public class ProductosController(IProductoService productos, ICategoriaService categorias) : Controller
{
    public async Task<IActionResult> Index(string? buscar, int? categoriaId)
    {
        // Obtener los productos y aplicar los filtros del listado.
        var lista = await productos.ObtenerTodosAsync();
        await CargarCategorias(categoriaId);
        ViewBag.Buscar = buscar;
        return View(lista.Where(p => (string.IsNullOrWhiteSpace(buscar) || p.Nombre.Contains(buscar, StringComparison.OrdinalIgnoreCase)) && (!categoriaId.HasValue || p.CategoriaId == categoriaId)).OrderBy(p => p.Nombre).ToList());
    }
    // Carga las opciones del dropdown y los nombres para las vistas. Repetir la carga si falla el POST.
    private async Task CargarCategorias(int? id = null)
    {
        var lista = (await categorias.ObtenerTodasAsync()).ToList();
        ViewBag.Categorias = new SelectList(lista, "Id", "Nombre", id);
        ViewBag.Nombres = lista.ToDictionary(c => c.Id, c => c.Nombre);
    }
    public async Task<IActionResult> Create()
    {
        await CargarCategorias();
        return View("Formulario", new ProductoForm());
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductoForm model) => await Guardar(model, false);
    public async Task<IActionResult> Edit(int id)
    {
        if (id <= 0) return NotFound();
        var p = await productos.ObtenerPorIdAsync(id);
        if (p == null) return NotFound();
        await CargarCategorias(p.CategoriaId);
        return View("Formulario", new ProductoForm { Id=p.Id, Nombre=p.Nombre, Precio=p.Precio, Stock=p.Stock, CategoriaId=p.CategoriaId });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductoForm model)
    {
        if (id <= 0 || id != model.Id) return BadRequest();
        return await Guardar(model, true);
    }
    // Comparte el guardado de creación y edición. No enviar la entidad directamente desde el formulario.
    private async Task<IActionResult> Guardar(ProductoForm model, bool editar)
    {
        // Guardar solamente si los datos del formulario son válidos.
        if (ModelState.IsValid)
        {
            try
            {
                var p = new Producto { Id=editar ? model.Id : 0, Nombre=model.Nombre, Precio=model.Precio, Stock=model.Stock, CategoriaId=model.CategoriaId };
                if (editar) await productos.ActualizarAsync(p); else await productos.CrearAsync(p);
                TempData["Mensaje"] = "Producto guardado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex) { ModelState.AddModelError("", ex.Message); }
            catch (InvalidOperationException ex) { ModelState.AddModelError("", ex.Message); }
            catch (DbUpdateException) { ModelState.AddModelError("", "No se pudo guardar el producto."); }
        }
        await CargarCategorias(model.CategoriaId);
        return View("Formulario", model);
    }
    public async Task<IActionResult> Details(int id)
    {
        if (id <= 0) return NotFound();
        var p = await productos.ObtenerPorIdAsync(id);
        if (p == null) return NotFound();
        await CargarCategorias();
        return View(p);
    }
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0) return NotFound();
        var p = await productos.ObtenerPorIdAsync(id);
        return p == null ? NotFound() : View(p);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    // La base de datos protege las referencias de ventas; conservar el manejo del error.
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (id <= 0) return NotFound();
        try { await productos.EliminarAsync(id); TempData["Mensaje"] = "Producto eliminado."; }
        catch (DbUpdateException) { TempData["Error"] = "No se pudo eliminar. El producto puede estar asociado a ventas."; }
        catch (InvalidOperationException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index));
    }
}
