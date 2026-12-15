using PuntoVenta.Application.Interfaces;
using PuntoVenta.Application.ViewModels;
using PuntoVenta.Domain.Interfaces;
using PuntoVenta.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Application.Services
{
    /*Parte 4 - Facturación y consultas (Kenry)
    -
    - Aquí están las REGLAS DE NEGOCIO de la venta:
    -    1. La venta debe tener un cliente que exista.
    -    2. La venta debe tener al menos un producto.
    -    3. La cantidad de cada producto debe ser mayor que 0.
    -    4. No se puede vender más cantidad que el stock disponible.
    -    5. El total de la venta es la suma de los subtotales (precio x cantidad) de sus líneas.
    -    6. La factura se genera automáticamente al confirmar la venta.
    - Si una regla no se cumple, se lanza InvalidOperationException con un mensaje claro y el controlador se lo muestra al usuario. En ese caso no se guarda nada.*/
    public class VentaService : IVentaService
    {
        private readonly IProductoRepository _productoRepository;
        private readonly IVentaRepository _ventaRepository;
        private readonly IClienteRepository _clienteRepository;
        private readonly IDetalleVentaRepository _detalleVentaRepository;

        // Comentario de Kenry: se agregaron IClienteRepository (para validar el cliente)
        // e IDetalleVentaRepository (para el reporte de productos más vendidos).
        public VentaService(
            IProductoRepository productoRepository,
            IVentaRepository ventaRepository,
            IClienteRepository clienteRepository,
            IDetalleVentaRepository detalleVentaRepository)
        {
            _productoRepository = productoRepository;
            _ventaRepository = ventaRepository;
            _clienteRepository = clienteRepository;
            _detalleVentaRepository = detalleVentaRepository;
        }

        public async Task<int> RegistrarVentaAsync(RegistrarVentaViewModel modelo)
        {
            if (modelo == null)
            {
                throw new InvalidOperationException("No se recibieron los datos de la venta.");
            }

            // Regla 1: el cliente es obligatorio y debe existir
            // Comentario de Kenry Wallace: antes no se validaba el cliente.
            if (modelo.ClienteId <= 0)
            {
                throw new InvalidOperationException("Debe seleccionar un cliente.");
            }

            var cliente = await _clienteRepository.ObtenerPorIdAsync(modelo.ClienteId);
            if (cliente == null)
            {
                throw new InvalidOperationException("El cliente seleccionado no existe.");
            }

            // Regla 2: la venta debe tener al menos un producto
            if (modelo.Productos == null || modelo.Productos.Count == 0)
            {
                throw new InvalidOperationException("La venta debe tener al menos un producto.");
            }

            var venta = new Venta
            {
                ClienteId = cliente.Id,
                Fecha = DateTime.Now,
                Detalles = new List<DetalleVenta>()
            };

            decimal total = 0;
            var productosAgregados = new List<int>();

            foreach (var item in modelo.Productos)
            {
                // Regla 3: la cantidad debe ser mayor que 0
                if (item.Cantidad <= 0)
                {
                    throw new InvalidOperationException("La cantidad de cada producto debe ser mayor que 0.");
                }

                /* Comentario de Kenry Wallace: un producto no puede venir en dos líneas.
                - Antes, si se agregaba el mismo producto dos veces (ej. 3 y 3 con stock 4), cada línea pasaba la validación por separado y el stock quedaba negativo.
                - La pantalla ya junta las líneas repetidas; esto es la protección del servidor.*/
                if (productosAgregados.Contains(item.ProductoId))
                {
                    throw new InvalidOperationException("Un producto no puede aparecer dos veces en la misma venta. Ajuste la cantidad en una sola línea.");
                }
                productosAgregados.Add(item.ProductoId);

                var producto = await _productoRepository.ObtenerPorIdAsync(item.ProductoId);
                if (producto == null)
                {
                    throw new InvalidOperationException("Uno de los productos seleccionados no existe.");
                }

                // Regla 4: no se puede vender más que el stock disponible
                if (item.Cantidad > producto.Stock)
                {
                    throw new InvalidOperationException(
                        $"No hay suficiente stock de \"{producto.Nombre}\". Disponible: {producto.Stock}, solicitado: {item.Cantidad}.");
                }

                // Subtotal de la línea = precio x cantidad
                decimal subtotal = producto.Precio * item.Cantidad;

                venta.Detalles.Add(new DetalleVenta
                {
                    ProductoId = producto.Id,
                    Cantidad = item.Cantidad,
                    // Se guarda el precio de HOY: si mañana cambia el precio del producto, esta venta y su factura no cambian.
                    PrecioUnitario = producto.Precio,
                    Subtotal = subtotal
                });

                total += subtotal;
            }

            // Regla 5: el total es la suma de los subtotales
            venta.Total = total;

            // Regla 6: la factura se crea junto con la venta.
            // El número correlativo (FAC-000001, FAC-000002...) lo asigna el repositorio dentro de la misma transacción en la que se guarda todo.
            venta.Factura = new Factura
            {
                Fecha = venta.Fecha,
                Total = venta.Total
            };

            // Guarda venta + detalles + factura + descuento de stock en UNA sola transacción
            await _ventaRepository.RegistrarAsync(venta);

            return venta.Id;
        }

        public async Task<IEnumerable<Venta>> ObtenerVentasAsync(DateTime? desde = null, DateTime? hasta = null)
        {
            // Si el usuario puso las fechas al revés, se intercambian
            if (desde.HasValue && hasta.HasValue && desde.Value > hasta.Value)
            {
                DateTime temporal = desde.Value;
                desde = hasta;
                hasta = temporal;
            }

            return await _ventaRepository.ObtenerTodasAsync(desde, hasta);
        }

        public async Task<Venta?> ObtenerVentaPorIdAsync(int id)
        {
            if (id <= 0)
            {
                return null;
            }

            return await _ventaRepository.ObtenerPorIdAsync(id);
        }

        public async Task<List<ProductoMasVendidoViewModel>> ObtenerProductosMasVendidosAsync(int cantidad = 10)
        {
            var detalles = await _detalleVentaRepository.ObtenerTodosAsync();

            var resultado = new List<ProductoMasVendidoViewModel>();

            // Se agrupan los detalles por producto y se suman las cantidades y los subtotales
            foreach (var grupo in detalles.GroupBy(d => d.ProductoId))
            {
                var primerDetalle = grupo.First();

                resultado.Add(new ProductoMasVendidoViewModel
                {
                    ProductoId = grupo.Key,
                    Producto = primerDetalle.Producto != null ? primerDetalle.Producto.Nombre : "Producto #" + grupo.Key,
                    CantidadVendida = grupo.Sum(d => d.Cantidad),
                    TotalVendido = grupo.Sum(d => d.Subtotal)
                });
            }

            return resultado
                .OrderByDescending(r => r.CantidadVendida)
                .ThenByDescending(r => r.TotalVendido)
                .Take(cantidad)
                .ToList();
        }

        public async Task AnularVentaAsync(int ventaId)
        {
            if (ventaId <= 0)
            {
                throw new InvalidOperationException(
                    "El identificador de la venta no es válido.");
            }

            await _ventaRepository.AnularAsync(ventaId);
        }
    }
}
