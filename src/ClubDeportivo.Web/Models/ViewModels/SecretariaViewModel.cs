
using System.ComponentModel.DataAnnotations;

namespace ClubDeportivo.Web.Models.ViewModels;

public class SecretariaViewModel
{
    [Required(ErrorMessage = "Ingresa el nombre.")]
    [StringLength(80, ErrorMessage = "El nombre no puede superar 80 caracteres.")]
    [Display(Name = "Nombre completo")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ingresa el correo electrónico.")]
    [EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
    [StringLength(120)]
    [Display(Name = "Correo electrónico")]
    public string Email { get; set; } = string.Empty;
}
