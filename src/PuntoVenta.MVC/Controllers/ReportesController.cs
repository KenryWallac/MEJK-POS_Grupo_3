using Microsoft.AspNetCore.Mvc;
using PuntoVenta.Application.Interfaces;

namespace PuntoVenta.MVC.Controllers
{
    /* Parte 4 - Facturación y consultas | Desarrollado por: Kenry Wallace

    Reportes:
    - Ventas por rango de fechas  -> listado de ventas con filtro Desde/Hasta (VentasController.Index)
    - Productos con poco stock    -> reporte de inventario que ya existía (InventarioController)
    - Productos más vendidos      -> MasVendidos (abajo)
    */
    public class ReportesController : Controller
    {
        private readonly IVentaService _ventaService;

        public ReportesController(IVentaService ventaService)
        {
            _ventaService = ventaService;
        }

        // GET: Reportes
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // GET: Reportes/MasVendidos
        [HttpGet]
        public async Task<IActionResult> MasVendidos()
        {
            var productos = await _ventaService.ObtenerProductosMasVendidosAsync(10);
            return View(productos);
        }
    }
}
