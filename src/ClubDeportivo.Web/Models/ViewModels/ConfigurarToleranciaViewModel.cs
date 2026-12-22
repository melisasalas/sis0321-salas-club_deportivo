using System.ComponentModel.DataAnnotations;

namespace ClubDeportivo.Web.Models.ViewModels;

public class ConfigurarToleranciaViewModel
{
    public int SocioId { get; set; }

    public string NombreSocio { get; set; } = string.Empty;

    [Range(0, 60, ErrorMessage = "La tolerancia debe estar entre 0 y 60 cuotas.")]
    [Display(Name = "Cuotas de tolerancia")]
    public int? CuotasTolerancia { get; set; }
}