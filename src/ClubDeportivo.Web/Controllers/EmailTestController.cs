
using ClubDeportivo.Web.Constants;
using ClubDeportivo.Web.Models.ViewModels;
using ClubDeportivo.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClubDeportivo.Web.Controllers;

[Authorize(Roles = Roles.Administrador)]
public class EmailTestController : Controller
{
    private readonly IEmailService _emailService;

    public EmailTestController(IEmailService emailService)
    {
        _emailService = emailService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(new PruebaCorreoViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enviar(
        PruebaCorreoViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", modelo);
        }

        try
        {
            var html = """
                <div style="font-family:Arial,sans-serif;padding:20px">
                    <h2>Club Deportivo</h2>
                    <p>¡Hola!</p>
                    <p>Este es un correo de prueba enviado
                    correctamente desde el sistema Club Deportivo.</p>
                    <p>La integración con Brevo está funcionando.</p>
                </div>
                """;

            await _emailService.EnviarAsync(
                modelo.Destinatario,
                "Prueba de correo - Club Deportivo",
                html);

            TempData["Mensaje"] =
                "Correo enviado correctamente. Revisa tu bandeja de entrada y spam.";

            return RedirectToAction(nameof(Index));
        }
        catch (Exception)
        {
            ModelState.AddModelError(
                string.Empty,
                "No se pudo enviar el correo. Verifica la configuración de Brevo y los registros de la aplicación.");

            return View("Index", modelo);
        }
    }
}
