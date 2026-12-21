using ClubDeportivo.Web.Constants;
using ClubDeportivo.Web.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClubDeportivo.Web.Controllers;

[Authorize(Roles = Roles.Administrador + "," + Roles.Secretaria)]
public class SaldosController : Controller
{
    private readonly ApplicationDbContext _context;

    public SaldosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Saldos
    public async Task<IActionResult> Index()
    {
        var saldos = await _context.SaldosSocios
            .AsNoTracking()
            .OrderByDescending(s => s.CuotasVencidasImpagas)
            .ThenBy(s => s.Apellido)
            .ThenBy(s => s.Nombre)
            .ToListAsync();

        return View(saldos);
    }
}