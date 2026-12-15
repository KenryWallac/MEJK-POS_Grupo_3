using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PuntoVenta.Application.Interfaces;
using PuntoVenta.Application.ViewModels;

namespace PuntoVenta.MVC.Controllers
{
    /* Parte 4 - Facturación y consultas | Desarrollado por: Kenry Wallace
    - El controlador NO usa el DbContext: solo habla con los servicios de la capa Application (IVentaService, IClienteService, IProductoService), que llegan por inyección de dependencias.
    //
    - Las ventas confirmadas NO se editan ni se eliminan, por eso aquí no existen acciones Edit ni Delete.
    */
    public class VentasController : Controller
    {
        private readonly IVentaService _ventaService;
        private readonly IClienteService _clienteService;
        private readonly IProductoService _productoService;

        public VentasController(
            IVentaService ventaService,
            IClienteService clienteService,
            IProductoService productoService)
        {
            _ventaService = ventaService;
            _clienteService = clienteService;
            _productoService = productoService;
        }

        // GET: Ventas
        // Listado de ventas (fecha, cliente, total). Se puede filtrar por rango de fechas.
        [HttpGet]
        public async Task<IActionResult> Index(DateTime? desde, DateTime? hasta)
        {
            var ventas = (await _ventaService.ObtenerVentasAsync(desde, hasta)).ToList();

            // Si el usuario puso las fechas al revés, el servicio las intercambia; aquí se muestran ordenadas
            if (desde.HasValue && hasta.HasValue && desde.Value > hasta.Value)
            {
                DateTime temporal = desde.Value;
                desde = hasta;
                hasta = temporal;
            }

            ViewBag.Desde = desde;
            ViewBag.Hasta = hasta;
            return View(ventas);
        }

        // GET: Ventas/Create
        // Pantalla para registrar una venta.
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await CargarListasAsync(null);
            return View(new RegistrarVentaViewModel());
        }

        // POST: Ventas/Create
        // Confirma la venta. Las reglas de negocio se validan en VentaService (capa Application).
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RegistrarVentaViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                await CargarListasAsync(modelo.ClienteId);
                return View(modelo);
            }

            try
            {
                int ventaId = await _ventaService.RegistrarVentaAsync(modelo);

                TempData["Exito"] = "Venta registrada correctamente. La factura se generó automáticamente.";

                // Se muestra la factura de la venta recién creada
                return RedirectToAction(nameof(Factura), new { id = ventaId });
            }
            catch (InvalidOperationException ex)
            {
                // Una regla de negocio no se cumplió (stock, cantidad, cliente...): no se guardó nada
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (Exception)
            {
                // Cualquier otro error: la transacción hizo ROLLBACK y no se guardó nada
                ModelState.AddModelError(string.Empty, "Ocurrió un error al registrar la venta. No se guardó nada; intente de nuevo.");
            }

            await CargarListasAsync(modelo.ClienteId);
            return View(modelo);
        }

        // GET: Ventas/Details/5
        // Detalle de la venta (solo lectura).
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var venta = await _ventaService.ObtenerVentaPorIdAsync(id);
            if (venta == null)
            {
                return NotFound();
            }

            return View(venta);
        }

        // GET: Ventas/Factura/5
        // Factura lista para imprimir. Se puede volver a consultar desde el listado de ventas.
        [HttpGet]
        public async Task<IActionResult> Factura(int id)
        {
            var venta = await _ventaService.ObtenerVentaPorIdAsync(id);
            if (venta == null || venta.Factura == null)
            {
                return NotFound();
            }

            return View(venta);
        }

        // Carga las listas de clientes y productos que necesita la pantalla de venta.
        // Solo se muestran los productos que tienen stock.
        private async Task CargarListasAsync(int? clienteId)
        {
            var clientes = (await _clienteService.ObtenerTodosAsync())
                .OrderBy(c => c.Nombre)
                .ToList();

            ViewBag.Clientes = new SelectList(clientes, "Id", "Nombre", clienteId);

            var productos = (await _productoService.ObtenerTodosAsync())
                .Where(p => p.Stock > 0)
                .OrderBy(p => p.Nombre)
                .ToList();

            ViewBag.Productos = productos;
        }

        // POST: Ventas/Anular/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Anular(int id)
        {
            try
            {
                await _ventaService.AnularVentaAsync(id);

                TempData["Exito"] =
                    "La venta fue anulada correctamente y el inventario ha sido actualizado.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (Exception)
            {
                TempData["Error"] =
                    "Ocurrió un error al anular la venta. No se realizaron cambios.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
