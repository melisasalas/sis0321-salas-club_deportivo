
using System.Text;
using System.Text.Encodings.Web;
using ClubDeportivo.Web.Models;
using ClubDeportivo.Web.Models.ViewModels;
using ClubDeportivo.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace ClubDeportivo.Web.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailService _emailService;
    private readonly ILogger<AccountController> _logger;

    public AccountController(
        SignInManager<ApplicationUser> signInManager,
        UserManager<ApplicationUser> userManager,
        IEmailService emailService,
        ILogger<AccountController> logger)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _emailService = emailService;
        _logger = logger;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new LoginViewModel
        {
            ReturnUrl = returnUrl
        });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Verificar que el socio haya confirmado su correo electrónico.
        var usuario = await _userManager.FindByEmailAsync(model.Email);

        if (usuario is not null &&
            usuario.SocioId.HasValue &&
            !usuario.EmailConfirmed)
        {
            ModelState.AddModelError(
                string.Empty,
                "Debes confirmar tu correo electrónico antes de iniciar sesión.");

            return View(model);
        }

        var resultado = await _signInManager.PasswordSignInAsync(
            model.Email,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        if (resultado.Succeeded)
        {
            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) &&
                Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        if (resultado.IsLockedOut)
        {
            ModelState.AddModelError(
                string.Empty,
                "La cuenta está bloqueada temporalmente. Intenta nuevamente más tarde.");
        }
        else
        {
            ModelState.AddModelError(
                string.Empty,
                "Correo electrónico o contraseña incorrectos.");
        }

        return View(model);
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ForgotPassword()
    {
        return View(new ForgotPasswordViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(
        ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);

        if (user is not null)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var code = WebEncoders.Base64UrlEncode(
                Encoding.UTF8.GetBytes(token));

            var callbackUrl = Url.Action(
                nameof(ResetPassword),
                "Account",
                new { email = model.Email, code },
                Request.Scheme);

            if (callbackUrl is not null)
            {
                var enlaceSeguro = HtmlEncoder.Default.Encode(callbackUrl);

                var html = $"""
                    <div style="font-family:Arial,sans-serif;padding:24px">
                        <h2>Club Deportivo</h2>
                        <p>Recibimos una solicitud para restablecer tu contraseña.</p>
                        <p>
                            <a href="{enlaceSeguro}"
                               style="background:#2563eb;color:white;
                               padding:12px 20px;text-decoration:none;
                               border-radius:6px">
                               Restablecer contraseña
                            </a>
                        </p>
                        <p>Si no solicitaste este cambio, ignora este mensaje.</p>
                    </div>
                    """;

                try
                {
                    await _emailService.EnviarAsync(
                        model.Email,
                        "Recuperación de contraseña - Club Deportivo",
                        html);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Error enviando recuperación de contraseña.");
                }
            }
        }

        return RedirectToAction(nameof(ForgotPasswordConfirmation));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ForgotPasswordConfirmation()
    {
        return View();
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ResetPassword(
        string? email,
        string? code)
    {
        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(code))
        {
            return BadRequest("El enlace de recuperación no es válido.");
        }

        return View(new ResetPasswordViewModel
        {
            Email = email,
            Code = code
        });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(
        ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);

        if (user is null)
        {
            return RedirectToAction(nameof(ResetPasswordConfirmation));
        }

        string token;

        try
        {
            token = Encoding.UTF8.GetString(
                WebEncoders.Base64UrlDecode(model.Code));
        }
        catch (FormatException)
        {
            ModelState.AddModelError(
                string.Empty,
                "El enlace de recuperación no es válido.");

            return View(model);
        }

        var resultado = await _userManager.ResetPasswordAsync(
            user,
            token,
            model.Password);

        if (resultado.Succeeded)
        {
            return RedirectToAction(nameof(ResetPasswordConfirmation));
        }

        foreach (var error in resultado.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ResetPasswordConfirmation()
    {
        return View();
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> ConfirmEmail(
        string? userId,
        string? code)
    {
        if (string.IsNullOrWhiteSpace(userId) ||
            string.IsNullOrWhiteSpace(code))
        {
            ViewBag.Mensaje = "El enlace de confirmación no es válido.";
            ViewBag.Exito = false;
            return View();
        }

        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
        {
            ViewBag.Mensaje = "No se encontró la cuenta.";
            ViewBag.Exito = false;
            return View();
        }

        string token;

        try
        {
            token = Encoding.UTF8.GetString(
                WebEncoders.Base64UrlDecode(code));
        }
        catch (FormatException)
        {
            ViewBag.Mensaje = "El enlace de confirmación no es válido.";
            ViewBag.Exito = false;
            return View();
        }

        var resultado = await _userManager.ConfirmEmailAsync(user, token);

        ViewBag.Exito = resultado.Succeeded;
        ViewBag.Mensaje = resultado.Succeeded
            ? "Tu correo electrónico fue confirmado correctamente."
            : "No se pudo confirmar el correo. El enlace puede haber caducado.";

        return View();
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();

        return RedirectToAction("Login", "Account");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
