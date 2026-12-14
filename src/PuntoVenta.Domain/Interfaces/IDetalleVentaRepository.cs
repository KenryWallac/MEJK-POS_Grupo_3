using PuntoVenta.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Domain.Interfaces
{
    public interface IDetalleVentaRepository
    {
        Task<IEnumerable<DetalleVenta>> ObtenerPorIdAsync(int VentaId);

        /*Comentario de Kenry: se agregó para el reporte de productos más vendidos.
        - Devuelve todos los detalles de venta con su producto incluido.*/
        Task<IEnumerable<DetalleVenta>> ObtenerTodosAsync();
    }
}
