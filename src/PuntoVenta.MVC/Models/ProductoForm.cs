using System.ComponentModel.DataAnnotations;
namespace PuntoVenta.MVC.Models;
public class ProductoForm
{
    public int Id { get; set; }
    [Required(ErrorMessage = "El nombre es obligatorio."), StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")] public string Nombre { get; set; } = "";
    [Range(typeof(decimal), "0.01", "9999999999999999.99", ErrorMessage = "El precio debe ser mayor que cero y estar dentro del rango permitido.")] public decimal Precio { get; set; }
    [Range(0, int.MaxValue, ErrorMessage = "El stock debe ser un número entero no negativo.")] public int Stock { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría válida."), Display(Name="Categoría")] public int CategoriaId { get; set; }
}