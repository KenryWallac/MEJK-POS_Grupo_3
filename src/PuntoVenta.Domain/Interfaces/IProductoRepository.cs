using PuntoVenta.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Domain.Interfaces
{
    public interface IProductoRepository
    {
        Task<IEnumerable<Producto>> ObtenerTodasAsync(string? nombre = null);
        Task<Producto?> ObtenerPorIdAsync(int id);
        Task AddAsync(Producto producto);
        Task UpdateAsync(Producto producto);
        Task DeleteAsync(Producto producto);
        Task<bool> TieneVentasAsync(int productoId);
    }
}
