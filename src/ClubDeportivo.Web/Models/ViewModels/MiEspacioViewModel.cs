
namespace ClubDeportivo.Web.Models.ViewModels;

public class MiEspacioViewModel
{
    public string NombreCompleto { get; set; } = string.Empty;
    public string Documento { get; set; } = string.Empty;
    public string? Correo { get; set; }
    public string? Telefono { get; set; }

    public int? CuotasTolerancia { get; set; }

    public int TotalCuotas { get; set; }
    public int CuotasPagadas { get; set; }
    public int CuotasPendientes { get; set; }
    public int CuotasVencidasImpagas { get; set; }

    public decimal TotalPendiente { get; set; }
    public decimal TotalPagado { get; set; }

    public int? Brecha { get; set; }
    public bool EstaEnMora { get; set; }

    public DateTime FechaCorte { get; set; }

    public List<MiCuotaItemViewModel> Cuotas { get; set; } = new();
    public List<MiPagoItemViewModel> Pagos { get; set; } = new();
}

public class MiCuotaItemViewModel
{
    public int CuotaId { get; set; }
    public string Periodo { get; set; } = string.Empty;
    public DateTime FechaVencimiento { get; set; }
    public decimal Monto { get; set; }
    public bool EstaPagada { get; set; }
    public DateTime? FechaPago { get; set; }
    public string Estado { get; set; } = string.Empty;
}

public class MiPagoItemViewModel
{
    public string Periodo { get; set; } = string.Empty;
    public DateTime FechaPago { get; set; }
    public decimal MontoPagado { get; set; }
    public string MetodoPago { get; set; } = string.Empty;
}
