using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Interfaces;
using PuntoVenta.Domain.Models;
using PuntoVenta.Infrastructure.Implementations.DbContexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Infrastructure.Implementations.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly PuntoVentaContext _context;
        public ProductoRepository(PuntoVentaContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Producto>> ObtenerTodasAsync(string? nombre = null)
        {
            var query = _context.Productos
                .Include(p => p.Categoria)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(nombre))
            {
                var filtro = nombre.Trim().ToLower();
                query = query.Where(p => p.Nombre.ToLower().Contains(filtro));
            }

            return await query.ToListAsync();
        }
        public async Task AddAsync(Producto producto)
        {
            await _context.Productos.AddAsync(producto);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Producto producto)
        {
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(Producto producto)
        {
            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
        }
        public async Task<Producto?> ObtenerPorIdAsync(int id)
        {
            return await _context.Productos
               .Include(p => p.Categoria)
               .FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task<bool> TieneVentasAsync(int productoId)
        {
            return await _context.DetallesVenta
                .AsNoTracking()
                .AnyAsync(d => d.ProductoId == productoId);
        }
    }
}
