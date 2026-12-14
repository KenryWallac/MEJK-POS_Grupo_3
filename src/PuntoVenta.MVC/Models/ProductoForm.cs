using System.ComponentModel.DataAnnotations;
namespace PuntoVenta.MVC.Models;
public class ProductoForm
{
    public int Id { get; set; }
    [Required(ErrorMessage = "El nombre es obligatorio."), StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")] public string Nombre { get; set; } = "";
    /* Comentario de Kenry: se agregó [Required] con mensaje en español a Precio, Stock y CategoriaId.
    - Sin esto, al dejar el campo vacío (por ejemplo, sin elegir categoría) salía el mensaje por defecto en inglés "The ... field is required." y se pide las validaciones en español.
    */
    [Required(ErrorMessage = "El precio es obligatorio.")]
    [Range(typeof(decimal), "0.01", "9999999999999999.99", ErrorMessage = "El precio debe ser mayor que cero y estar dentro del rango permitido.")] public decimal Precio { get; set; }
    [Required(ErrorMessage = "El stock es obligatorio.")]
    [Range(0, int.MaxValue, ErrorMessage = "El stock debe ser un número entero no negativo.")] public int Stock { get; set; }
    [Required(ErrorMessage = "Seleccione una categoría.")]
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una categoría válida."), Display(Name="Categoría")] public int CategoriaId { get; set; }
}
