
using System.ComponentModel.DataAnnotations;

namespace ClubDeportivo.Web.Models.ViewModels;

public class CuotaViewModel
{
    [Required(ErrorMessage = "Debes seleccionar un socio.")]
    [Display(Name = "Socio")]
    public int SocioId { get; set; }

    [Required(ErrorMessage = "El período es obligatorio.")]
    [RegularExpression(
        @"^\d{4}-(0[1-9]|1[0-2])$",
        ErrorMessage = "El período debe tener el formato AAAA-MM. Ejemplo: 2026-12.")]
    [StringLength(7)]
    [Display(Name = "Período")]
    public string Periodo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha de vencimiento es obligatoria.")]
    [Display(Name = "Fecha de vencimiento")]
    public DateTime FechaVencimiento { get; set; } =
        DateTime.Today.AddDays(30);

    [Required(ErrorMessage = "El monto es obligatorio.")]
    [Range(
        typeof(decimal),
        "0.01",
        "9999999999.99",
        ErrorMessage = "El monto debe ser mayor que cero.",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true)]
    [Display(Name = "Monto de la cuota")]
    public decimal Monto { get; set; }
}
