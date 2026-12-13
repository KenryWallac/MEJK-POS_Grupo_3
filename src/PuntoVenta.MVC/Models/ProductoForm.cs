using System.ComponentModel.DataAnnotations;
namespace PuntoVenta.MVC.Models;
public class ProductoForm
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Nombre { get; set; } = "";
    [Range(typeof(decimal), "0.01", "9999999999999999.99")] public decimal Precio { get; set; }
    [Range(0, int.MaxValue)] public int Stock { get; set; }
    [Range(1, int.MaxValue), Display(Name="Categoría")] public int CategoriaId { get; set; }
}