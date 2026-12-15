using Microsoft.EntityFrameworkCore;
using PuntoVenta.Domain.Interfaces;
using PuntoVenta.Domain.Models;
using PuntoVenta.Infrastructure.Implementations.DbContexts;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace PuntoVenta.Infrastructure.Implementations.Repositories
{
    // Parte 4 - Facturación y consultas (Kenry Wallace)
    public class VentaRepository : IVentaRepository
    {
        private readonly PuntoVentaContext _context;

        public VentaRepository(PuntoVentaContext context)
        {
            _context = context;
        }

        /* Guarda la venta, sus detalles, la factura y el descuento de stock en UNA sola transacción.
        -  Si algo falla, se hace ROLLBACK y no se guarda nada (igual que BEGIN TRAN / COMMIT / ROLLBACK en SQL).*/
        
        /*  Comentario de Kenry: mejoras sobre la versión anterior:
        - El número de factura ahora es correlativo de verdad: cantidad de facturas + 1.
        - Antes usaba el Id de la venta, y SQL Server puede saltarse números de Id (por ejemplo después de reiniciar el servidor o de una venta que falló).
        - La transacción es Serializable: mientras se guarda una venta, otra venta al mismo tiempo no puede tomar el mismo stock ni repetir el número de factura.
        - Se recarga cada producto desde la base de datos dentro de la transacción, para validar con el stock más reciente.
        - Todo se guarda con un solo SaveChangesAsync.
        */
        public async Task RegistrarAsync(Venta venta)
        {
            using var transaction =
                await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            try
            {
                // 1. Validar otra vez el stock (ya dentro de la transacción) y descontarlo
                foreach (var detalle in venta.Detalles)
                {
                    var producto = await _context.Productos.FindAsync(detalle.ProductoId);

                    if (producto == null)
                        throw new InvalidOperationException(
                            "Uno de los productos de la venta ya no existe.");

                    // Leer el stock actual desde la base de datos
                    await _context.Entry(producto).ReloadAsync();

                    if (producto.Stock < detalle.Cantidad)
                        throw new InvalidOperationException(
                            $"No hay suficiente stock de \"{producto.Nombre}\". Disponible: {producto.Stock}.");

                    producto.Stock = producto.Stock - detalle.Cantidad;
                }

                // 2. Crear la factura con su número correlativo: FAC-000001, FAC-000002... (las facturas no se borran nunca, por eso contar + 1 da el siguiente número)
                int cantidadFacturas = await _context.Facturas.CountAsync();

                if (venta.Factura == null)
                {
                    venta.Factura = new Factura
                    {
                        Fecha = venta.Fecha,
                        Total = venta.Total
                    };
                }

                venta.Factura.Numero = $"FAC-{cantidadFacturas + 1:D6}";

                // 3. Guardar la venta. EF guarda también sus detalles y su factura (están dentro de "venta") y los productos con el stock ya descontado.
                _context.Ventas.Add(venta);

                await _context.SaveChangesAsync();

                // 4. Confirmar la transacción (COMMIT)
                await transaction.CommitAsync();
            }
            catch
            {
                // Si algo falló: deshacer todo (ROLLBACK)
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<Venta>> ObtenerTodasAsync(DateTime? desde = null, DateTime? hasta = null)
        {
            var consulta = _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Factura)
                .AsNoTracking()
                .AsQueryable();

            // Comentario de Kenry: filtro opcional por rango de fechas (reporte de ventas)
            if (desde.HasValue)
            {
                DateTime inicio = desde.Value.Date;
                consulta = consulta.Where(v => v.Fecha >= inicio);
            }

            if (hasta.HasValue)
            {
                // Hasta el final de ese día (menor que el día siguiente a las 00:00)
                DateTime fin = hasta.Value.Date.AddDays(1);
                consulta = consulta.Where(v => v.Fecha < fin);
            }

            return await consulta
                .OrderByDescending(v => v.Fecha)
                .ToListAsync();
        }

        public async Task<Venta?> ObtenerPorIdAsync(int id)
        {
            return await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles)
                    .ThenInclude(d => d.Producto)
                .Include(v => v.Factura)
                .AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == id);
        }
        public async Task AnularAsync(int ventaId)
        {
            using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                // 1. Buscar la venta con sus detalles y factura.
                // Se utiliza seguimiento de EF para poder modificar los registros.
                var venta = await _context.Ventas
                    .Include(v => v.Detalles)
                        .ThenInclude(d => d.Producto)
                    .Include(v => v.Factura)
                    .FirstOrDefaultAsync(v => v.Id == ventaId);

                if (venta == null)
                {
                    throw new InvalidOperationException(
                        "La venta que intenta anular no existe.");
                }

                // 2. Verificar que tenga factura.
                if (venta.Factura == null)
                {
                    throw new InvalidOperationException(
                        "La venta no tiene una factura asociada.");
                }

                // 3. Evitar anular una factura dos veces.
                if (venta.Factura.Estado == "Anulada")
                {
                    throw new InvalidOperationException(
                        "Esta venta ya se encuentra anulada.");
                }

                // 4. Devolver al inventario las cantidades vendidas.
                foreach (var detalle in venta.Detalles)
                {
                    var producto = await _context.Productos
                        .FirstOrDefaultAsync(p => p.Id == detalle.ProductoId);

                    if (producto == null)
                    {
                        throw new InvalidOperationException(
                            $"No se encontró el producto con ID {detalle.ProductoId}.");
                    }

                    producto.Stock += detalle.Cantidad;
                }

                // 5. Cambiar el estado de la factura.
                venta.Factura.Estado = "Anulada";

                // 6. Guardar todos los cambios.
                await _context.SaveChangesAsync();

                // 7. Confirmar la transacción.
                await transaction.CommitAsync();
            }
            catch
            {
                // Si algo falla, no se devuelve parcialmente el inventario.
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
