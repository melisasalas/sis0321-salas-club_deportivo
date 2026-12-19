using System.ComponentModel.DataAnnotations;

namespace ClubDeportivo.Web.Models.Entities;

public class Socio
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string Apellido { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string Documento { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Telefono { get; set; }

    [EmailAddress]
    [StringLength(120)]
    public string? Correo { get; set; }

    public int? CuotasTolerancia { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

    public ICollection<Cuota> Cuotas { get; set; } = new List<Cuota>();
}
