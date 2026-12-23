
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClubDeportivo.Web.Models.Entities;

public class NotificacionMora
{
    public int Id { get; set; }

    [Required]
    public int SocioId { get; set; }

    public Socio Socio { get; set; } = null!;

    public DateTime FechaCorte { get; set; }

    public DateTime FechaIntento { get; set; } = DateTime.UtcNow;

    [Required]
    [StringLength(120)]
    public string Destinatario { get; set; } = string.Empty;

    public int CuotasVencidasImpagas { get; set; }

    public int CuotasTolerancia { get; set; }

    public int Brecha { get; set; }

    [Required]
    [StringLength(20)]
    public string Estado { get; set; } = "Pendiente";

    [StringLength(2000)]
    public string? DetalleError { get; set; }
}
