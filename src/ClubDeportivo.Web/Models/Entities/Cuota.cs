using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClubDeportivo.Web.Models.Entities;

public class Cuota
{
    public int Id { get; set; }

    [Required]
    public int SocioId { get; set; }

    public Socio Socio { get; set; } = null!;

    [Required]
    [StringLength(7)]
    public string Periodo { get; set; } = string.Empty;

    public DateTime FechaEmision { get; set; } = DateTime.UtcNow;

    public DateTime FechaVencimiento { get; set; }

    [Column(TypeName = "numeric(12,2)")]
    public decimal Monto { get; set; }

    public Pago? Pago { get; set; }
}
