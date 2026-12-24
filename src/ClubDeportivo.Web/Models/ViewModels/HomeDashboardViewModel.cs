using ClubDeportivo.Web.Models.ReadModels;

namespace ClubDeportivo.Web.Models.ViewModels;

public class HomeDashboardViewModel
{
    public int TotalSocios { get; set; }

    public int TotalSociosEnAlerta { get; set; }

    public int BrechaTotal { get; set; }

    public int TotalCuotasVencidasImpagas { get; set; }

    public DateTime? FechaCorte { get; set; }

    public List<AlertaMoraView> Alertas { get; set; } = new();
}