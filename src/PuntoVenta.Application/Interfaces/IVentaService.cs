using PuntoVenta.Application.ViewModels;
using PuntoVenta.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Application.Interfaces
{
    // Parte 4 - Facturación y consultas (Kenry Wallace)
    public interface IVentaService
    {
        /* Comentario de Kenry Wallace: ahora devuelve el Id de la venta creada, para poder mostrar su factura justo después de confirmarla.*/
        Task<int> RegistrarVentaAsync(RegistrarVentaViewModel modelo);

        // Comentario de Kenry: "desde" y "hasta" son opcionales (reporte por rango de fechas).
        Task<IEnumerable<Venta>> ObtenerVentasAsync(DateTime? desde = null, DateTime? hasta = null);

        Task<Venta?> ObtenerVentaPorIdAsync(int id);

        // Comentario de Kenry: reporte de productos más vendidos.
        Task<List<ProductoMasVendidoViewModel>> ObtenerProductosMasVendidosAsync(int cantidad = 10);
        Task AnularVentaAsync(int ventaId);
    }
}
