namespace PuntoVenta.Application.ViewModels
{
    // Parte 4 - Facturación y consultas (Kenry Wallace)
    // Una fila del reporte "Productos más vendidos".
    public class ProductoMasVendidoViewModel
    {
        public int ProductoId { get; set; }
        public string Producto { get; set; } = string.Empty;
        public int CantidadVendida { get; set; }
        public decimal TotalVendido { get; set; }
    }
}
