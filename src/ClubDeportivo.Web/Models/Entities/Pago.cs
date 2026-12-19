using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClubDeportivo.Web.Models.Entities;

public class Pago
{
    public int Id { get; set; }

    public int CuotaId { get; set; }

    public Cuota Cuota { get; set; } = null!;

    public DateTime FechaPago { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "numeric(12,2)")]
    public decimal MontoPagado { get; set; }

    [Required]
    [StringLength(40)]
    public string MetodoPago { get; set; } = string.Empty;
}
