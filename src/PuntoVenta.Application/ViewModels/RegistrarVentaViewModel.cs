using System.ComponentModel.DataAnnotations;

namespace PuntoVenta.Application.ViewModels
{
    // Parte 4 - Facturación y consultas (Kenry Wallace)
    // Datos que envía la pantalla "Nueva venta": el cliente y la lista de productos con su cantidad.
    /*Comentario de Kenry Wallace: se agregaron validaciones (DataAnnotations) con mensajes en español.
    // Son la primera barrera; las reglas de negocio de verdad están en VentaService (capa Application).*/
    public class RegistrarVentaViewModel
    {
        [Display(Name = "Cliente")]
        [Required(ErrorMessage = "Seleccione un cliente.")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cliente.")]
        public int ClienteId { get; set; }

        public List<ProductoVentaViewModel> Productos { get; set; }
            = new();
    }

    // Una línea de la venta: qué producto y cuántas unidades.
    public class ProductoVentaViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un producto válido.")]
        public int ProductoId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que 0.")]
        public int Cantidad { get; set; }
    }
}
