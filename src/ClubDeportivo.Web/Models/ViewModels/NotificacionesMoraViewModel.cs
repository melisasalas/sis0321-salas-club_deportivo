
namespace ClubDeportivo.Web.Models.ViewModels;

public class NotificacionesMoraViewModel
{
    public DateTime FechaCorte { get; set; }

    public int TotalEnAlerta { get; set; }

    public int TotalEnviados { get; set; }

    public int TotalFallidos { get; set; }

    public List<NotificacionMoraItemViewModel> Socios { get; set; } = new();
}

public class NotificacionMoraItemViewModel
{
    public int SocioId { get; set; }

    public string NombreCompleto { get; set; } = string.Empty;

    public string Documento { get; set; } = string.Empty;

    public string? Correo { get; set; }

    public int CuotasVencidasImpagas { get; set; }

    public int CuotasTolerancia { get; set; }

    public int Brecha { get; set; }

    public bool YaEnviado { get; set; }

    public string? EstadoUltimoIntento { get; set; }

    public string? DetalleError { get; set; }
}
