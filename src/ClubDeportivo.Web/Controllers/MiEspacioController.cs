
using ClubDeportivo.Web.Constants;
using ClubDeportivo.Web.Data;
using ClubDeportivo.Web.Models;
using ClubDeportivo.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClubDeportivo.Web.Controllers;

[Authorize(Roles = Roles.Socio)]
public class MiEspacioController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public MiEspacioController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        // Obtener la cuenta autenticada, nunca un SocioId de la URL.
        var usuario = await _userManager.GetUserAsync(User);

        if (usuario == null || usuario.SocioId == null)
        {
            return Forbid();
        }

        var socio = await _context.Socios
            .AsNoTracking()
            .Include(s => s.Cuotas)
                .ThenInclude(c => c.Pago)
            .FirstOrDefaultAsync(s => s.Id == usuario.SocioId.Value);

        if (socio == null)
        {
            return NotFound();
        }

        // Fecha actual de Bolivia (UTC-4).
        var fechaCorte = DateTime.UtcNow.AddHours(-4).Date;

        var cuotas = socio.Cuotas
            .OrderByDescending(c => c.FechaVencimiento)
            .ThenByDescending(c => c.Periodo)
            .ToList();

        var modelo = new MiEspacioViewModel
        {
            NombreCompleto = $"{socio.Nombre} {socio.Apellido}",
            Documento = socio.Documento,
            Correo = socio.Correo,
            Telefono = socio.Telefono,
            CuotasTolerancia = socio.CuotasTolerancia,
            FechaCorte = fechaCorte,
            TotalCuotas = cuotas.Count,

            CuotasPagadas = cuotas.Count(c => c.Pago != null),

            CuotasPendientes = cuotas.Count(c => c.Pago == null),

            CuotasVencidasImpagas = cuotas.Count(c =>
                c.Pago == null &&
                c.FechaVencimiento.Date < fechaCorte),

            TotalPendiente = cuotas
                .Where(c => c.Pago == null)
                .Sum(c => c.Monto),

            TotalPagado = cuotas
                .Where(c => c.Pago != null)
                .Sum(c => c.Pago!.MontoPagado),

            Cuotas = cuotas.Select(c =>
            {
                var pagada = c.Pago != null;
                var vencida = !pagada &&
                              c.FechaVencimiento.Date < fechaCorte;

                return new MiCuotaItemViewModel
                {
                    CuotaId = c.Id,
                    Periodo = c.Periodo,
                    FechaVencimiento = c.FechaVencimiento,
                    Monto = c.Monto,
                    EstaPagada = pagada,
                    FechaPago = c.Pago?.FechaPago,
                    Estado = pagada
                        ? "Pagada"
                        : vencida
                            ? "Vencida"
                            : "Pendiente"
                };
            }).ToList(),

            Pagos = cuotas
                .Where(c => c.Pago != null)
                .Select(c => new MiPagoItemViewModel
                {
                    Periodo = c.Periodo,
                    FechaPago = c.Pago!.FechaPago,
                    MontoPagado = c.Pago.MontoPagado,
                    MetodoPago = c.Pago.MetodoPago
                })
                .OrderByDescending(p => p.FechaPago)
                .ToList()
        };

        // La mora se calcula con la misma regla estricta del proyecto:
        // cuotas vencidas impagas > tolerancia.
        if (modelo.CuotasTolerancia.HasValue)
        {
            modelo.Brecha = modelo.CuotasVencidasImpagas -
                            modelo.CuotasTolerancia.Value;

            modelo.EstaEnMora = modelo.Brecha > 0;
        }

        return View(modelo);
    }
}
