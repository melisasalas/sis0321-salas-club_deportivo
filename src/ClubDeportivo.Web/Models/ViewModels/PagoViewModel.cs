using System.ComponentModel.DataAnnotations;

namespace ClubDeportivo.Web.Models.ViewModels;

public class PagoViewModel
{
    [Required(ErrorMessage = "Debes seleccionar una cuota.")]
    [Display(Name = "Cuota pendiente")]
    public int CuotaId { get; set; }

    [Required(ErrorMessage = "La fecha de pago es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de pago")]
    public DateTime FechaPago { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Selecciona un método de pago.")]
    [StringLength(40)]
    [Display(Name = "Método de pago")]
    public string MetodoPago { get; set; } = string.Empty;
}