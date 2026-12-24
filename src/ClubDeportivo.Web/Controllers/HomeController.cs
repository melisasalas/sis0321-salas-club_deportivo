using System.Diagnostics;
using ClubDeportivo.Web.Constants;
using ClubDeportivo.Web.Data;
using ClubDeportivo.Web.Models;
using ClubDeportivo.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClubDeportivo.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // Socios registrados.
        var totalSocios = await _context.Socios
            .AsNoTracking()
            .CountAsync();

        // Cuotas vencidas impagas de todos los socios.
        var totalCuotasVencidas = await _context.SaldosSocios
            .AsNoTracking()
            .SumAsync(s => (int?)s.CuotasVencidasImpagas) ?? 0;

        // Obtener las alertas ordenadas por mayor brecha.
        var alertas = await _context.AlertasMora
            .AsNoTracking()
            .OrderByDescending(a => a.Brecha)
            .ThenByDescending(a => a.CuotasVencidasImpagas)
            .ThenBy(a => a.Apellido)
            .ThenBy(a => a.Nombre)
            .ToListAsync();

        // Fecha de corte de las vistas SQL.
        var fechaCorte = await _context.SaldosSocios
            .AsNoTracking()
            .Select(s => (DateTime?)s.FechaCorte)
            .FirstOrDefaultAsync();

        var modelo = new HomeDashboardViewModel
        {
            TotalSocios = totalSocios,

            TotalSociosEnAlerta = alertas.Count,

            BrechaTotal = alertas.Sum(a => a.Brecha),

            TotalCuotasVencidasImpagas = totalCuotasVencidas,

            FechaCorte = fechaCorte,

            Alertas = alertas
        };

        return View(modelo);
    }

    [Authorize(Roles = Roles.Administrador)]
    public IActionResult Privacy()
    {
        return View();
    }

    [AllowAnonymous]
    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}