using ClubDeportivo.Web.Constants;
using ClubDeportivo.Web.Data;
using ClubDeportivo.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClubDeportivo.Web.Controllers;

[Authorize(Roles = Roles.Administrador + "," + Roles.Secretaria)]
public class ResumenController : Controller
{
    private readonly ApplicationDbContext _context;

    public ResumenController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Resumen
    public async Task<IActionResult> Index()
    {
        var alertas = _context.AlertasMora.AsNoTracking();

        var totalSocios = await alertas.CountAsync();

        var brechaTotal = await alertas
            .Select(a => (int?)a.Brecha)
            .SumAsync() ?? 0;

        var fechaCorte = await alertas
            .Select(a => (DateTime?)a.FechaCorte)
            .FirstOrDefaultAsync();

        var modelo = new ResumenMoraViewModel
        {
            TotalSociosEnAlerta = totalSocios,
            BrechaTotal = brechaTotal,
            FechaCorte = fechaCorte
        };

        return View(modelo);
    }
}