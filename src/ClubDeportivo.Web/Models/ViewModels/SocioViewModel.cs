using System.ComponentModel.DataAnnotations;

namespace ClubDeportivo.Web.Models.ViewModels;

public class SocioViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(80, ErrorMessage = "El nombre no puede superar los 80 caracteres.")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido es obligatorio.")]
    [StringLength(80, ErrorMessage = "El apellido no puede superar los 80 caracteres.")]
    [Display(Name = "Apellido")]
    public string Apellido { get; set; } = string.Empty;

    [Required(ErrorMessage = "El documento es obligatorio.")]
    [StringLength(30, ErrorMessage = "El documento no puede superar los 30 caracteres.")]
    [Display(Name = "Documento de identidad")]
    public string Documento { get; set; } = string.Empty;

    [StringLength(30, ErrorMessage = "El teléfono no puede superar los 30 caracteres.")]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    [EmailAddress(ErrorMessage = "Ingresa un correo electrónico válido.")]
    [StringLength(120, ErrorMessage = "El correo no puede superar los 120 caracteres.")]
    [Display(Name = "Correo electrónico")]
    public string? Correo { get; set; }

    [Range(0, 60, ErrorMessage = "La tolerancia debe estar entre 0 y 60 cuotas.")]
    [Display(Name = "Cuotas de tolerancia")]
    public int? CuotasTolerancia { get; set; }

    [Display(Name = "Socio activo")]
    public bool Activo { get; set; } = true;
}