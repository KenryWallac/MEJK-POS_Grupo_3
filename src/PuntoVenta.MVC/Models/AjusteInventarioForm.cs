using System.ComponentModel.DataAnnotations;
namespace PuntoVenta.MVC.Models;
public class AjusteInventarioForm
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Seleccione un tipo de movimiento.")] public string Tipo { get; set; } = "Entrada";
    // Comentario de Kenry: se agregó [Required] con mensaje en español (si se dejaba vacío salía en inglés).
    [Required(ErrorMessage = "La cantidad es obligatoria.")]
    [Range(0, int.MaxValue, ErrorMessage = "La cantidad debe ser un número entero no negativo.")] public int Cantidad { get; set; }
}
