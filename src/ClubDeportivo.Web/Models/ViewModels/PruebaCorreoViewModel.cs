
using System.ComponentModel.DataAnnotations;

namespace ClubDeportivo.Web.Models.ViewModels;

public class PruebaCorreoViewModel
{
    [Required(ErrorMessage = "Ingresa un correo.")]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    [Display(Name = "Correo destinatario")]
    public string Destinatario { get; set; } = string.Empty;
}
