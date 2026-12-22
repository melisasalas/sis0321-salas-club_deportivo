using System.ComponentModel.DataAnnotations.Schema;

namespace ClubDeportivo.Web.Models.ReadModels;

public class AlertaMoraView
{
    [Column("socio_id")]
    public int SocioId { get; set; }

    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Column("apellido")]
    public string Apellido { get; set; } = string.Empty;

    [Column("documento")]
    public string Documento { get; set; } = string.Empty;

    [Column("cuotas_vencidas_impagas")]
    public int CuotasVencidasImpagas { get; set; }

    [Column("cuotas_tolerancia")]
    public int CuotasTolerancia { get; set; }

    [Column("brecha")]
    public int Brecha { get; set; }

    [Column("fecha_corte")]
    public DateTime FechaCorte { get; set; }
}