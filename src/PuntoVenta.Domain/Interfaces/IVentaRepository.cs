using PuntoVenta.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Domain.Interfaces
{
    // Parte 4 - Facturación y consultas (Kenry Wallace)
    public interface IVentaRepository
    {
        /* Comentario de Kenry: se agregaron los parámetros "desde" y "hasta" (opcionales) para el reporte de ventas por rango de fechas. Si no se envían, devuelve todas las ventas.*/
        Task<IEnumerable<Venta>> ObtenerTodasAsync(DateTime? desde = null, DateTime? hasta = null);

        Task<Venta?> ObtenerPorIdAsync(int id);

        // Guarda la venta, sus detalles, la factura y el descuento de stock en una sola transacción.
        Task RegistrarAsync(Venta venta);

        Task AnularAsync(int ventaId);
    }
}
