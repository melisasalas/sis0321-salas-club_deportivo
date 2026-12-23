using ClubDeportivo.Web.Constants;
using ClubDeportivo.Web.Data;
using ClubDeportivo.Web.Models.Entities;
using ClubDeportivo.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ClubDeportivo.Web.Controllers;

[Authorize(Roles = Roles.Administrador + "," + Roles.Secretaria)]
public class CuotasController : Controller
{
    private readonly ApplicationDbContext _context;
private readonly ILogger<CuotasController> _logger;

public CuotasController(
    ApplicationDbContext context,
    ILogger<CuotasController> logger)
{
    _context = context;
    _logger = logger;
}

    // GET: /Cuotas
    public async Task<IActionResult> Index()
    {
        var cuotas = await _context.Cuotas
            .AsNoTracking()
            .Include(c => c.Socio)
            .Include(c => c.Pago)
            .OrderByDescending(c => c.Periodo)
            .ThenBy(c => c.Socio.Apellido)
            .ThenBy(c => c.Socio.Nombre)
            .ToListAsync();

        return View(cuotas);
    }

    // GET: /Cuotas/Create
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await CargarSociosActivosAsync();

        return View(new CuotaViewModel
        {
            Periodo = DateTime.Today.ToString("yyyy-MM"),
            FechaVencimiento = DateTime.Today.AddDays(30)
        });
    }

    // POST: /Cuotas/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CuotaViewModel modelo)
    {
        if (modelo.FechaVencimiento == default ||
            modelo.FechaVencimiento.Year < 2000)
        {
            ModelState.AddModelError(
                nameof(modelo.FechaVencimiento),
                "Ingresa una fecha de vencimiento válida.");
        }

        if (!ModelState.IsValid)
        {
            await CargarSociosActivosAsync();
            return View(modelo);
        }

        var socio = await _context.Socios
            .FirstOrDefaultAsync(s =>
                s.Id == modelo.SocioId && s.Activo);

        if (socio is null)
        {
            ModelState.AddModelError(
                nameof(modelo.SocioId),
                "El socio seleccionado no existe o está inactivo.");

            await CargarSociosActivosAsync();
            return View(modelo);
        }

        var periodo = modelo.Periodo.Trim();

        var cuotaExiste = await _context.Cuotas
            .AnyAsync(c =>
                c.SocioId == modelo.SocioId &&
                c.Periodo == periodo);

        if (cuotaExiste)
        {
            ModelState.AddModelError(
                nameof(modelo.Periodo),
                "Este socio ya tiene una cuota registrada para ese período.");

            await CargarSociosActivosAsync();
            return View(modelo);
        }

        var cuota = new Cuota
        {
            SocioId = modelo.SocioId,
            Periodo = periodo,
            FechaEmision = DateTime.UtcNow,
            FechaVencimiento = DateTime.SpecifyKind(
    modelo.FechaVencimiento.Date,
    DateTimeKind.Utc),
            Monto = modelo.Monto
        };

        _context.Cuotas.Add(cuota);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
{
    _logger.LogError(
        ex,
        "Error al emitir cuota. SocioId: {SocioId}, Periodo: {Periodo}",
        modelo.SocioId,
        periodo);

    ModelState.AddModelError(
        string.Empty,
        "No se pudo emitir la cuota. Revisa la consola de ejecución para identificar el motivo.");

    await CargarSociosActivosAsync();
    return View(modelo);
}

        TempData["MensajeExito"] =
            $"La cuota de {socio.Nombre} {socio.Apellido} correspondiente a {periodo} fue emitida correctamente.";

        return RedirectToAction(nameof(Index));
    }

    private async Task CargarSociosActivosAsync()
    {
        var socios = await _context.Socios
            .AsNoTracking()
            .Where(s => s.Activo)
            .OrderBy(s => s.Apellido)
            .ThenBy(s => s.Nombre)
            .Select(s => new
            {
                s.Id,
                NombreCompleto = s.Nombre + " " +
                                 s.Apellido + " - " + s.Documento
            })
            .ToListAsync();

        ViewBag.Socios = new SelectList(
            socios,
            "Id",
            "NombreCompleto");
    }
}