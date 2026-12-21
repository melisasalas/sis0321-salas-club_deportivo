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
public class PagosController : Controller
{
    private readonly ApplicationDbContext _context;

    public PagosController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Pagos
    public async Task<IActionResult> Index()
    {
        var pagos = await _context.Pagos
            .AsNoTracking()
            .Include(p => p.Cuota)
                .ThenInclude(c => c.Socio)
            .OrderByDescending(p => p.FechaPago)
            .ToListAsync();

        return View(pagos);
    }

    // GET: /Pagos/Create
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await CargarCuotasPendientesAsync();

        return View(new PagoViewModel
        {
            FechaPago = DateTime.Today
        });
    }

    // POST: /Pagos/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PagoViewModel modelo)
    {
        if (modelo.FechaPago == default ||
            modelo.FechaPago.Date > DateTime.Today)
        {
            ModelState.AddModelError(
                nameof(modelo.FechaPago),
                "La fecha de pago debe ser válida y no puede ser futura.");
        }

        if (!ModelState.IsValid)
        {
            await CargarCuotasPendientesAsync();
            return View(modelo);
        }

        // Consultar la cuota y comprobar que todavía no tenga pago.
        var cuota = await _context.Cuotas
            .Include(c => c.Socio)
            .Include(c => c.Pago)
            .FirstOrDefaultAsync(c => c.Id == modelo.CuotaId);

        if (cuota is null)
        {
            ModelState.AddModelError(
                nameof(modelo.CuotaId),
                "La cuota seleccionada no existe.");

            await CargarCuotasPendientesAsync();
            return View(modelo);
        }

        if (cuota.Pago is not null)
        {
            ModelState.AddModelError(
                nameof(modelo.CuotaId),
                "Esta cuota ya fue pagada. No se permite registrar otro pago.");

            await CargarCuotasPendientesAsync();
            return View(modelo);
        }

        var pago = new Pago
        {
            CuotaId = cuota.Id,
            FechaPago = DateTime.SpecifyKind(
                modelo.FechaPago.Date,
                DateTimeKind.Utc),
            MontoPagado = cuota.Monto,
            MetodoPago = modelo.MetodoPago.Trim()
        };

        _context.Pagos.Add(pago);

        try
        {
            // SaveChanges ejecuta el INSERT de forma atómica.
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // El índice único de CuotaId protege también
            // contra dos solicitudes simultáneas.
            ModelState.AddModelError(
                string.Empty,
                "No se pudo registrar el pago. La cuota pudo haber sido pagada por otra solicitud. Actualiza la página e inténtalo nuevamente.");

            await CargarCuotasPendientesAsync();
            return View(modelo);
        }

        TempData["MensajeExito"] =
            $"Pago de {cuota.Monto:N2} Bs. registrado correctamente para {cuota.Socio.Nombre} {cuota.Socio.Apellido}.";

        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCuotasPendientesAsync()
    {
        var cuotas = await _context.Cuotas
            .AsNoTracking()
            .Where(c => c.Pago == null)
            .Include(c => c.Socio)
            .OrderBy(c => c.Socio.Apellido)
            .ThenBy(c => c.Periodo)
            .Select(c => new
            {
                c.Id,
                Descripcion =
                    c.Socio.Nombre + " " +
                    c.Socio.Apellido +
                    " | " + c.Periodo +
                    " | " + c.Monto.ToString() + " Bs."
            })
            .ToListAsync();

        ViewBag.Cuotas = new SelectList(
            cuotas,
            "Id",
            "Descripcion");
    }
}