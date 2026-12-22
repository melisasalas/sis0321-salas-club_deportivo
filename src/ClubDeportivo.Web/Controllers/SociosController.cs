using ClubDeportivo.Web.Constants;
using ClubDeportivo.Web.Data;
using ClubDeportivo.Web.Models.Entities;
using ClubDeportivo.Web.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClubDeportivo.Web.Controllers;

[Authorize(Roles = Roles.Administrador + "," + Roles.Secretaria)]
public class SociosController : Controller
{
    private readonly ApplicationDbContext _context;

    public SociosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Socios
    public async Task<IActionResult> Index()
    {
        var socios = await _context.Socios
            .AsNoTracking()
            .OrderBy(s => s.Apellido)
            .ThenBy(s => s.Nombre)
            .ToListAsync();

        return View(socios);
    }

    // GET: /Socios/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View(new SocioViewModel());
    }

    // POST: /Socios/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SocioViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        var documento = modelo.Documento.Trim();

        var documentoExiste = await _context.Socios
            .AnyAsync(s => s.Documento == documento);

        if (documentoExiste)
        {
            ModelState.AddModelError(
                nameof(modelo.Documento),
                "Ya existe un socio registrado con ese documento.");

            return View(modelo);
        }

        var socio = new Socio
        {
            Nombre = modelo.Nombre.Trim(),
            Apellido = modelo.Apellido.Trim(),
            Documento = documento,
            Telefono = string.IsNullOrWhiteSpace(modelo.Telefono)
                ? null
                : modelo.Telefono.Trim(),
            Correo = string.IsNullOrWhiteSpace(modelo.Correo)
                ? null
                : modelo.Correo.Trim(),
            CuotasTolerancia = modelo.CuotasTolerancia,
            Activo = modelo.Activo,
            FechaRegistro = DateTime.UtcNow
        };

        _context.Socios.Add(socio);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                nameof(modelo.Documento),
                "No se pudo registrar el socio. Comprueba que el documento no esté registrado.");

            return View(modelo);
        }

        TempData["MensajeExito"] =
            $"El socio {socio.Nombre} {socio.Apellido} fue registrado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    // GET: /Socios/ConfigurarTolerancia/5
    [HttpGet]
    public async Task<IActionResult> ConfigurarTolerancia(int id)
    {
        var socio = await _context.Socios
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (socio is null)
        {
            return NotFound();
        }

        var modelo = new ConfigurarToleranciaViewModel
        {
            SocioId = socio.Id,
            NombreSocio = $"{socio.Nombre} {socio.Apellido}",
            CuotasTolerancia = socio.CuotasTolerancia
        };

        return View(modelo);
    }

    // POST: /Socios/ConfigurarTolerancia
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfigurarTolerancia(
        ConfigurarToleranciaViewModel modelo)
    {
        var socio = await _context.Socios
            .FirstOrDefaultAsync(s => s.Id == modelo.SocioId);

        if (socio is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            modelo.NombreSocio =
                $"{socio.Nombre} {socio.Apellido}";

            return View(modelo);
        }

        socio.CuotasTolerancia = modelo.CuotasTolerancia;

        await _context.SaveChangesAsync();

        TempData["MensajeExito"] =
            $"La tolerancia de {socio.Nombre} {socio.Apellido} fue actualizada correctamente.";

        return RedirectToAction(nameof(Index));
    }
}