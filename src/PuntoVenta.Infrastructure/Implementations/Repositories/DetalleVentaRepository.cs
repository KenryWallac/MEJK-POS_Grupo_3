using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Interfaces;
using PuntoVenta.Domain.Models;
using PuntoVenta.Infrastructure.Implementations.DbContexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Infrastructure.Implementations.Repositories
{
    public class DetalleVentaRepository : IDetalleVentaRepository
    {
        private readonly PuntoVentaContext _context;
        public DetalleVentaRepository(PuntoVentaContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<DetalleVenta>> ObtenerPorIdAsync(int ventaId)
        {
            return await _context.DetallesVenta
                .AsNoTracking()
                .Where(d => d.VentaId == ventaId)
                .ToListAsync();
        }

        // Comentario de Kenry: se agregó para el reporte de productos más vendidos.
        public async Task<IEnumerable<DetalleVenta>> ObtenerTodosAsync()
        {
            return await _context.DetallesVenta
                .Include(d => d.Producto)
                .Include(d => d.Venta)
                    .ThenInclude(v => v.Factura)
                .Where(d => d.Venta.Factura != null
                    && d.Venta.Factura.Estado == "Emitida")
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
