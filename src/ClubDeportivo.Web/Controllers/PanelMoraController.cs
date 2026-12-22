using ClubDeportivo.Web.Constants;
using ClubDeportivo.Web.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClubDeportivo.Web.Controllers;

[Authorize(Roles = Roles.Administrador + "," + Roles.Secretaria)]
public class PanelMoraController : Controller
{
    private readonly ApplicationDbContext _context;

    public PanelMoraController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /PanelMora
    public async Task<IActionResult> Index()
    {
        var alertas = await _context.AlertasMora
            .AsNoTracking()
            .OrderByDescending(a => a.Brecha)
            .ThenByDescending(a => a.CuotasVencidasImpagas)
            .ThenBy(a => a.Apellido)
            .ThenBy(a => a.Nombre)
            .ToListAsync();

        return View(alertas);
    }
}