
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

    // =========================================================
    // INICIAR SESIÓN
    // =========================================================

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

        var usuario = await _userManager.FindByEmailAsync(
            model.Email.Trim());

        // Los socios deben confirmar su correo antes de ingresar.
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
            model.Email.Trim(),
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

    // =========================================================
    // RECUPERAR CONTRASEÑA
    // =========================================================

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

        var usuario = await _userManager.FindByEmailAsync(
            model.Email.Trim());

        // No revelar si el correo está registrado.
        if (usuario is not null)
        {
            try
            {
                var token = await _userManager
                    .GeneratePasswordResetTokenAsync(usuario);

                var codigo = WebEncoders.Base64UrlEncode(
                    Encoding.UTF8.GetBytes(token));

                var enlace = Url.Action(
                    nameof(ResetPassword),
                    "Account",
                    new
                    {
                        email = usuario.Email,
                        code = codigo
                    },
                    Request.Scheme);

                if (enlace is not null)
                {
                    var enlaceSeguro = HtmlEncoder.Default.Encode(enlace);

                    var html = $"""
                        <div style="font-family:Arial,sans-serif;padding:24px">
                            <h2>Club Deportivo</h2>
                            <p>Recibimos una solicitud para restablecer tu contraseña.</p>
                            <p>
                                <a href="{enlaceSeguro}"
                                   style="background:#713b91;color:white;
                                   padding:12px 20px;text-decoration:none;
                                   border-radius:6px">
                                   Restablecer contraseña
                                </a>
                            </p>
                            <p>Si no solicitaste este cambio, ignora este mensaje.</p>
                        </div>
                        """;

                    await _emailService.EnviarAsync(
                        usuario.Email!,
                        "Recuperación de contraseña - Club Deportivo",
                        html);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error enviando recuperación de contraseña a {Email}.",
                    usuario.Email);
            }
        }

        return RedirectToAction(
            nameof(ForgotPasswordConfirmation));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ForgotPasswordConfirmation()
    {
        return View();
    }

    // =========================================================
    // RESTABLECER CONTRASEÑA
    // También se utiliza para activar invitaciones.
    // =========================================================

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ResetPassword(
        string? email,
        string? code)
    {
        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(code))
        {
            return BadRequest(
                "El enlace de recuperación no es válido.");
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

        var usuario = await _userManager.FindByEmailAsync(
            model.Email.Trim());

        if (usuario is null)
        {
            return RedirectToAction(
                nameof(ResetPasswordConfirmation));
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
            usuario,
            token,
            model.Password);

        if (!resultado.Succeeded)
        {
            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    error.Description);
            }

            return View(model);
        }

        // Si el usuario demuestra que tiene acceso al correo
        // mediante el enlace de configuración, confirmamos su email.
        if (!usuario.EmailConfirmed)
        {
            var tokenConfirmacion = await _userManager
                .GenerateEmailConfirmationTokenAsync(usuario);

            var confirmacion = await _userManager.ConfirmEmailAsync(
                usuario,
                tokenConfirmacion);

            if (!confirmacion.Succeeded)
            {
                _logger.LogError(
                    "La contraseña se actualizó, pero no se pudo confirmar el correo de {Email}.",
                    usuario.Email);

                foreach (var error in confirmacion.Errors)
                {
                    _logger.LogError(
                        "Error de confirmación: {Description}",
                        error.Description);
                }
            }
        }

        return RedirectToAction(
            nameof(ResetPasswordConfirmation));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ResetPasswordConfirmation()
    {
        return View();
    }

    // =========================================================
    // CONFIRMAR CORREO ELECTRÓNICO
    // =========================================================

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> ConfirmEmail(
        string? userId,
        string? code)
    {
        if (string.IsNullOrWhiteSpace(userId) ||
            string.IsNullOrWhiteSpace(code))
        {
            ViewBag.Mensaje =
                "El enlace de confirmación no es válido.";

            ViewBag.Exito = false;

            return View();
        }

        var usuario = await _userManager.FindByIdAsync(userId);

        if (usuario is null)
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
            ViewBag.Mensaje =
                "El enlace de confirmación no es válido.";

            ViewBag.Exito = false;

            return View();
        }

        var resultado = await _userManager.ConfirmEmailAsync(
            usuario,
            token);

        ViewBag.Exito = resultado.Succeeded;

        ViewBag.Mensaje = resultado.Succeeded
            ? "Tu correo electrónico fue confirmado correctamente."
            : "No se pudo confirmar el correo. El enlace puede haber caducado.";

        return View();
    }

    // =========================================================
    // CERRAR SESIÓN
    // =========================================================

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();

        return RedirectToAction(
            "Login",
            "Account");
    }

    // =========================================================
    // ACCESO DENEGADO
    // =========================================================

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
