using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Domain.Models
{
    public class Factura
    {
        public int Id { get; set; }
        public string Numero { get; set; } = null!;
        public DateTime Fecha { get; set; }
        public int VentaId { get; set; }
        public decimal Total { get; set; }
        public Venta Venta { get; set; } = null!;
        public string Estado { get; set; } = "Emitida";
    }
}
