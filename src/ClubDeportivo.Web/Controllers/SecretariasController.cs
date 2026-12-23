
using System.Text;
using ClubDeportivo.Web.Constants;
using ClubDeportivo.Web.Models;
using ClubDeportivo.Web.Models.ViewModels;
using ClubDeportivo.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace ClubDeportivo.Web.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class SecretariasController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailService _emailService;
    private readonly ILogger<SecretariasController> _logger;

    public SecretariasController(
        UserManager<ApplicationUser> userManager,
        IEmailService emailService,
        ILogger<SecretariasController> logger)
    {
        _userManager = userManager;
        _emailService = emailService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var secretarias = await _userManager.GetUsersInRoleAsync(
            Roles.Secretaria);

        return View(secretarias);
    }

    [HttpGet]
    public IActionResult Crear()
    {
        return View(new SecretariaViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(SecretariaViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim().ToLowerInvariant();

        var existente = await _userManager.FindByEmailAsync(email);

        if (existente is not null)
        {
            ModelState.AddModelError(
                nameof(model.Email),
                "Ya existe una cuenta con ese correo.");

            return View(model);
        }

        var usuario = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = false
        };

        var resultado = await _userManager.CreateAsync(usuario);

        if (!resultado.Succeeded)
        {
            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        var resultadoRol = await _userManager.AddToRoleAsync(
            usuario,
            Roles.Secretaria);

        if (!resultadoRol.Succeeded)
        {
            await _userManager.DeleteAsync(usuario);

            foreach (var error in resultadoRol.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        var enviado = await EnviarInvitacionAsync(usuario);

        if (enviado)
        {
            TempData["MensajeExito"] =
                "La cuenta fue creada y se envió la invitación al correo.";
        }
        else
        {
            TempData["MensajeError"] =
                "La cuenta fue creada, pero no se pudo enviar el correo. " +
                "Puedes reenviar la invitación desde el listado.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EnviarInvitacion(string id)
    {
        var usuario = await _userManager.FindByIdAsync(id);

        if (usuario is null ||
            !await _userManager.IsInRoleAsync(usuario, Roles.Secretaria))
        {
            return NotFound();
        }

        if (usuario.EmailConfirmed)
        {
            TempData["MensajeError"] =
                "Esta secretaria ya confirmó su correo.";

            return RedirectToAction(nameof(Index));
        }

        var enviado = await EnviarInvitacionAsync(usuario);

        TempData[enviado ? "MensajeExito" : "MensajeError"] = enviado
            ? "La invitación se envió nuevamente."
            : "No se pudo enviar el correo. Inténtalo otra vez.";

        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> EnviarInvitacionAsync(
        ApplicationUser usuario)
    {
        try
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(
                usuario);

            var codigo = WebEncoders.Base64UrlEncode(
                Encoding.UTF8.GetBytes(token));

            var enlace = Url.Action(
                "ResetPassword",
                "Account",
                new
                {
                    email = usuario.Email,
                    code = codigo
                },
                Request.Scheme);

            if (string.IsNullOrWhiteSpace(enlace))
            {
                throw new InvalidOperationException(
                    "No se pudo generar el enlace de invitación.");
            }

            var html = $"""
                <div style="font-family:Arial,sans-serif;max-width:600px;margin:auto;">
                    <h2>Bienvenida al Club Deportivo</h2>
                    <p>El administrador ha creado una cuenta para ti con el rol de secretaria.</p>
                    <p>Para establecer tu contraseña y activar tu acceso, pulsa el siguiente enlace:</p>
                    <p>
                        <a href="{enlace}"
                           style="background:#713b91;color:white;padding:12px 20px;text-decoration:none;border-radius:6px;">
                            Configurar mi contraseña
                        </a>
                    </p>
                    <p>Si no esperabas esta invitación, puedes ignorar este mensaje.</p>
                </div>
                """;

            await _emailService.EnviarAsync(
                usuario.Email!,
                "Invitación - Club Deportivo",
                html);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error al enviar invitación a {Email}",
                usuario.Email);

            return false;
        }
    }
}
