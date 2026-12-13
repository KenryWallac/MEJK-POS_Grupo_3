using System.ComponentModel.DataAnnotations;
namespace PuntoVenta.MVC.Models;
public class CategoriaForm
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    public string Nombre { get; set; } = "";
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }
}