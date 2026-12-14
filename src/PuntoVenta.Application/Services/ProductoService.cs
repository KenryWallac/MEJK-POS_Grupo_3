using PuntoVenta.Application.Interfaces;
using PuntoVenta.Domain.Interfaces;
using PuntoVenta.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Application.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _productoRepository;
        private readonly ICategoriaRepository _categoriaRepository;
        public ProductoService(
            IProductoRepository productoRepository,
            ICategoriaRepository categoriaRepository)
        {
            _productoRepository = productoRepository;
            _categoriaRepository = categoriaRepository;
        }
        public Task<IEnumerable<Producto>> ObtenerTodosAsync(string? nombre = null) => 
            _productoRepository.ObtenerTodasAsync(nombre);
        public async Task<Producto?> ObtenerPorIdAsync(int id)
        {
            ValidarId(id);
            return await _productoRepository.ObtenerPorIdAsync(id);
        }
        public async Task CrearAsync(Producto producto)
        {
            ValidarProducto(producto);
            await ValidarCategoriaAsync(producto.CategoriaId);
            producto.Nombre = producto.Nombre.Trim();
            await _productoRepository.AddAsync(producto);
        }
        public async Task ActualizarAsync(Producto producto)
        {
            ValidarProducto(producto);
            ValidarId(producto.Id);
            await ValidarCategoriaAsync(producto.CategoriaId);

            var existente = await _productoRepository.ObtenerPorIdAsync(producto.Id)
                ?? throw new InvalidOperationException("El producto indicado no existe.");

            existente.Nombre = producto.Nombre.Trim();
            existente.Precio = producto.Precio;
            existente.Stock = producto.Stock;
            existente.CategoriaId = producto.CategoriaId;

            await _productoRepository.UpdateAsync(existente);
        }

        public async Task EliminarAsync(int id)
        {
            ValidarId(id);
            var producto = await _productoRepository.ObtenerPorIdAsync(id)
                ?? throw new InvalidOperationException("El producto indicado no existe.");

            if (await _productoRepository.TieneVentasAsync(id))
                throw new InvalidOperationException("No se puede eliminar el producto porque ya aparece en una venta.");

            await _productoRepository.DeleteAsync(producto);
        }

        private async Task ValidarCategoriaAsync(int categoriaId)
        {
            ValidarId(categoriaId);
            var categoria = await _categoriaRepository.ObtenerPorIdAsync(categoriaId);
            if (categoria is null)
                throw new InvalidOperationException("La categoría seleccionada no existe.");
        }
        private static void ValidarProducto(Producto producto)
        {
            ArgumentNullException.ThrowIfNull(producto);
            if (string.IsNullOrWhiteSpace(producto.Nombre))
                throw new ArgumentException("El nombre del producto es obligatorio.");
            if (producto.Nombre.Trim().Length > 100)
                throw new ArgumentException("El nombre no puede superar los 100 caracteres.");
            if (producto.Precio <= 0)
                throw new ArgumentException("El precio debe ser mayor que cero.");
            if (producto.Stock < 0)
                throw new ArgumentException("El stock no puede ser negativo.");
        }
        private static void ValidarId(int id)
        {
            if (id <= 0) throw new ArgumentException("El identificador debe ser mayor que cero.");
        }
    }
}
