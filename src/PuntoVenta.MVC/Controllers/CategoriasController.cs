using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Domain.Models;
using PuntoVenta.MVC.Models;
namespace PuntoVenta.MVC.Controllers;
public class CategoriasController(ICategoriaService categorias) : Controller
{
    public async Task<IActionResult> Index()
    {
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
}