using System.ComponentModel.DataAnnotations;
namespace PuntoVenta.MVC.Models;
public class AjusteInventarioForm
{
    public int Id { get; set; }
    [Required] public string Tipo { get; set; } = "Entrada";
    [Range(0, int.MaxValue)] public int Cantidad { get; set; }
}