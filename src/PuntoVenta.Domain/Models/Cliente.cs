using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace PuntoVenta.Domain.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
        public string Nombre { get; set; } = null!;

        [Display(Name = "Cédula / RNC")]
        [Required(ErrorMessage = "La cédula o RNC es obligatoria.")]
        [StringLength(11, ErrorMessage = "La cédula o RNC no puede superar los 11 caracteres.")]
        public string CedulaRnc { get; set; } = null!;

        [Display(Name = "Teléfono")]
        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [StringLength(10, ErrorMessage = "El teléfono no puede superar los 10 caracteres.")]
        public string Telefono { get; set; } = null!;
        
        [Display(Name = "Correo Electrónico")]
        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
        [StringLength(100, ErrorMessage = "El correo no puede superar los 100 caracteres.")]
        public string Correo { get; set; } = null!;
        public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
    }
}
