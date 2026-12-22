
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using ClubDeportivo.Web.Constants;
using ClubDeportivo.Web.Data;
using ClubDeportivo.Web.Models;
using ClubDeportivo.Web.Models.Entities;
using ClubDeportivo.Web.Models.ViewModels;
using ClubDeportivo.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;

namespace ClubDeportivo.Web.Controllers;

[Authorize(Roles = Roles.Administrador + "," + Roles.Secretaria)]
public class SociosController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailService _emailService;
    private readonly ILogger<SociosController> _logger;

    public SociosController(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        IEmailService emailService,
        ILogger<SociosController> logger)
    {
        _context = context;
        _userManager = userManager;
        _emailService = emailService;
        _logger = logger;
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

    // POST: /Socios/EnviarInvitacion/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EnviarInvitacion(int id)
    {
        var socio = await _context.Socios
            .FirstOrDefaultAsync(s => s.Id == id);

        if (socio is null)
        {
            return NotFound();
        }

        if (!socio.Activo)
        {
            TempData["MensajeError"] =
                "No se puede invitar a un socio inactivo.";

            return RedirectToAction(nameof(Index));
        }

        if (string.IsNullOrWhiteSpace(socio.Correo))
        {
            TempData["MensajeError"] =
                "El socio debe tener un correo electrónico registrado.";

            return RedirectToAction(nameof(Index));
        }

        var correo = socio.Correo.Trim();
        var usuario = await _userManager.FindByEmailAsync(correo);

        if (usuario is not null)
        {
            if (usuario.SocioId != socio.Id)
            {
                TempData["MensajeError"] =
                    "Ese correo ya está asociado a otra cuenta del sistema.";

                return RedirectToAction(nameof(Index));
            }
        }
        else
        {
            usuario = new ApplicationUser
            {
                UserName = correo,
                Email = correo,
                EmailConfirmed = false,
                SocioId = socio.Id
            };

            var resultadoCreacion = await _userManager.CreateAsync(
                usuario,
                GenerarContrasenaTemporal());

            if (!resultadoCreacion.Succeeded)
            {
                TempData["MensajeError"] =
                    "No se pudo crear la cuenta: " +
                    string.Join(" ", resultadoCreacion.Errors.Select(e => e.Description));

                return RedirectToAction(nameof(Index));
            }

            var resultadoRol = await _userManager.AddToRoleAsync(
                usuario,
                Roles.Socio);

            if (!resultadoRol.Succeeded)
            {
                await _userManager.DeleteAsync(usuario);

                TempData["MensajeError"] =
                    "No se pudo asignar el rol Socio. Verifica que el rol exista.";

                return RedirectToAction(nameof(Index));
            }
        }

        if (usuario.EmailConfirmed)
        {
            TempData["MensajeError"] =
                "La cuenta de este socio ya tiene el correo confirmado.";

            return RedirectToAction(nameof(Index));
        }

        try
        {
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(
                usuario);

            var codigo = WebEncoders.Base64UrlEncode(
                Encoding.UTF8.GetBytes(token));

            var enlace = Url.Action(
                "ConfirmEmail",
                "Account",
                new { userId = usuario.Id, code = codigo },
                Request.Scheme);

            if (enlace is null)
            {
                throw new InvalidOperationException(
                    "No se pudo generar el enlace de confirmación.");
            }

            var enlaceSeguro = HtmlEncoder.Default.Encode(enlace);

            var html = $"""
                <div style="font-family:Arial,sans-serif;padding:24px">
                    <h2>Bienvenido al Club Deportivo</h2>
                    <p>Hola {HtmlEncoder.Default.Encode(socio.Nombre)},</p>
                    <p>Se ha creado tu cuenta para acceder al sistema.</p>
                    <p>Confirma tu correo electrónico para activar tu cuenta:</p>
                    <p>
                        <a href="{enlaceSeguro}"
                           style="background:#2563eb;color:white;
                           padding:12px 20px;text-decoration:none;
                           border-radius:6px">
                           Confirmar mi correo
                        </a>
                    </p>
                    <p>Si no esperabas esta invitación, puedes ignorar este mensaje.</p>
                </div>
                """;

            await _emailService.EnviarAsync(
                correo,
                "Activa tu cuenta - Club Deportivo",
                html);

            TempData["MensajeExito"] =
                $"Invitación enviada a {correo}.";
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "No se pudo enviar la invitación al socio {SocioId}.",
                socio.Id);

            TempData["MensajeError"] =
                "La cuenta se creó, pero no se pudo enviar el correo. " +
                "Puedes volver a pulsar Enviar invitación para intentarlo nuevamente.";
        }

        return RedirectToAction(nameof(Index));
    }

    private static string GenerarContrasenaTemporal()
    {
        const string mayusculas = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        const string minusculas = "abcdefghijkmnopqrstuvwxyz";
        const string numeros = "23456789";
        const string especiales = "!@#$%*-_";

        var todos = mayusculas + minusculas + numeros + especiales;

        var caracteres = new List<char>
        {
            mayusculas[RandomNumberGenerator.GetInt32(mayusculas.Length)],
            minusculas[RandomNumberGenerator.GetInt32(minusculas.Length)],
            numeros[RandomNumberGenerator.GetInt32(numeros.Length)],
            especiales[RandomNumberGenerator.GetInt32(especiales.Length)]
        };

        while (caracteres.Count < 24)
        {
            caracteres.Add(todos[
                RandomNumberGenerator.GetInt32(todos.Length)]);
        }

        for (var i = caracteres.Count - 1; i > 0; i--)
        {
            var j = RandomNumberGenerator.GetInt32(i + 1);
            (caracteres[i], caracteres[j]) =
                (caracteres[j], caracteres[i]);
        }

        return new string(caracteres.ToArray());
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
