using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.MVC.Models;
namespace PuntoVenta.MVC.Controllers;
public class InventarioController(IProductoService productos, ICategoriaService categorias) : Controller
{
    // Centraliza los filtros usados por el listado, reporte y CSV.
    public async Task<IActionResult> Index(string? buscar, int? categoriaId, string? estado)
    {
        var lista = (await productos.ObtenerTodosAsync()).ToList();
        var cats = (await categorias.ObtenerTodasAsync()).ToList();
        ViewBag.Categorias = new SelectList(cats, "Id", "Nombre", categoriaId);
        ViewBag.Nombres = cats.ToDictionary(c => c.Id, c => c.Nombre);
        // Los indicadores se calculan antes de aplicar los filtros.
        ViewBag.Total = lista.Count;
        ViewBag.Unidades = lista.Sum(p => (long)p.Stock);
        ViewBag.Valor = lista.Sum(p => p.Precio * p.Stock);
        ViewBag.Agotados = lista.Count(p => p.Stock == 0);
        ViewBag.Bajos = lista.Count(p => p.Stock > 0 && p.Stock <= 5);
        ViewBag.Buscar = buscar;
        ViewBag.Estados = new SelectList(new[] {"Disponible", "Bajo", "Agotado"}, estado);
        ViewBag.CategoriaId = categoriaId;
        ViewBag.Estado = estado;
        return View(lista.Where(p => (string.IsNullOrWhiteSpace(buscar) || p.Nombre.Contains(buscar, StringComparison.OrdinalIgnoreCase)) &&
            (!categoriaId.HasValue || p.CategoriaId == categoriaId) &&
            (estado switch { "Disponible" => p.Stock > 5, "Bajo" => p.Stock > 0 && p.Stock <= 5, "Agotado" => p.Stock == 0, _ => true })).OrderBy(p => p.Stock).ThenBy(p => p.Nombre).ToList());
    }
    public async Task<IActionResult> Ajustar(int id)
    {
        if (id <= 0) return NotFound();
        var p = await productos.ObtenerPorIdAsync(id);
        if (p == null) return NotFound();
        ViewBag.Producto = p;
        return View(new AjusteInventarioForm { Id = id });
    }
    [HttpPost, ValidateAntiForgeryToken]
    // Releer el producto y validar en servidor. La vista previa JS no es una garantía de stock.
    public async Task<IActionResult> Ajustar(int id, AjusteInventarioForm model)
    {
        if (id <= 0 || id != model.Id) return BadRequest();
        var p = await productos.ObtenerPorIdAsync(id);
        if (p == null) return NotFound();
        ViewBag.Producto = p;
        if (model.Tipo != "Entrada" && model.Tipo != "Salida" && model.Tipo != "Ajuste")
            ModelState.AddModelError(nameof(model.Tipo), "Movimiento inválido.");
        if (model.Tipo != "Ajuste" && model.Cantidad <= 0)
            ModelState.AddModelError(nameof(model.Cantidad), "La cantidad debe ser mayor que cero.");
        // Calcular el stock según el tipo de movimiento.
        long nuevo = model.Cantidad;
        if (model.Tipo == "Entrada")
        {
            nuevo = (long)p.Stock + model.Cantidad;
        }
        else if (model.Tipo == "Salida")
        {
            nuevo = (long)p.Stock - model.Cantidad;
        }
        // En un ajuste, la cantidad representa el stock final.
        if (nuevo < 0 || nuevo > int.MaxValue)
            ModelState.AddModelError(nameof(model.Cantidad), "Existencias insuficientes o cantidad fuera de rango.");
        if (ModelState.IsValid)
        {
            try
            {
                await productos.ActualizarAsync(new PuntoVenta.Domain.Models.Producto { Id=p.Id, Nombre=p.Nombre, Precio=p.Precio, CategoriaId=p.CategoriaId, Stock=(int)nuevo });
                TempData["Mensaje"] = "Inventario actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex) { ModelState.AddModelError("", ex.Message); }
            catch (InvalidOperationException ex) { ModelState.AddModelError("", ex.Message); }
            catch (DbUpdateException) { ModelState.AddModelError("", "No se pudo actualizar el inventario."); }
        }
        return View(model);
    }

    // Reutiliza el listado filtrado; la vista calcula sus propios totales.
    public async Task<IActionResult> Reporte(string? buscar, int? categoriaId, string? estado)
    {
        var resultado = (ViewResult)await Index(buscar, categoriaId, estado);
        return View("Reporte", resultado.Model);
    }
    // Exporta los mismos productos filtrados, con formato numérico independiente de la región.
    public async Task<IActionResult> ExportarCsv(string? buscar, int? categoriaId, string? estado)
    {
        var resultado = (ViewResult)await Index(buscar, categoriaId, estado);
        var lista = (IEnumerable<PuntoVenta.Domain.Models.Producto>)resultado.Model!;
        var nombres = (Dictionary<int,string>)ViewBag.Nombres;
        var csv = new System.Text.StringBuilder("Producto,Categoría,Precio unitario,Stock,Valor total\r\n");
        // Escapar textos para evitar fórmulas y problemas con las comillas del CSV.
        string Texto(string valor)
        {
            if (valor.Length > 0 && "=+-@\t\r\n".Contains(valor[0])) valor = "'" + valor;
            return "\"" + valor.Replace("\"", "\"\"") + "\"";
        }
        foreach (var p in lista)
        {
            csv.AppendLine(string.Join(",", Texto(p.Nombre), Texto(nombres.GetValueOrDefault(p.CategoriaId, "")),
                p.Precio.ToString("F2", System.Globalization.CultureInfo.InvariantCulture),
                p.Stock.ToString(System.Globalization.CultureInfo.InvariantCulture),
                (p.Precio * p.Stock).ToString("F2", System.Globalization.CultureInfo.InvariantCulture)));
        }
        return File(System.Text.Encoding.UTF8.GetBytes("\uFEFF" + csv.ToString()), "text/csv; charset=utf-8", "inventario.csv");
    }
}