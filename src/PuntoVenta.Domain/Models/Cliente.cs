using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Domain.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string CedulaRnc { get; set; } = null!;
        public string Telefono { get; set; } = null!;
        public string Correo { get; set; } = null!;
        public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
    }
}
