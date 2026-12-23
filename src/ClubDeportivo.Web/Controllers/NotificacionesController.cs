
using System.Text.Encodings.Web;
using ClubDeportivo.Web.Constants;
using ClubDeportivo.Web.Data;
using ClubDeportivo.Web.Models.Entities;
using ClubDeportivo.Web.Models.ViewModels;
using ClubDeportivo.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClubDeportivo.Web.Controllers;

[Authorize(Roles = Roles.Administrador + "," + Roles.Secretaria)]
public class NotificacionesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IEmailService _emailService;

    public NotificacionesController(
        ApplicationDbContext context,
        IEmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var alertas = await _context.AlertasMora
            .AsNoTracking()
            .OrderByDescending(a => a.Brecha)
            .ToListAsync();

        var ids = alertas.Select(a => a.SocioId).ToList();

        var socios = await _context.Socios
            .AsNoTracking()
            .Where(s => ids.Contains(s.Id))
            .ToDictionaryAsync(s => s.Id);

        var fechaCorte = alertas.FirstOrDefault()?.FechaCorte.Date
                         ?? new DateTime(2026, 12, 21);

        var historial = await _context.NotificacionesMora
            .AsNoTracking()
            .Where(n => ids.Contains(n.SocioId) &&
                        n.FechaCorte == DateTime.SpecifyKind(
                            fechaCorte, DateTimeKind.Utc))
            .OrderByDescending(n => n.FechaIntento)
            .ToListAsync();

        var ultimoIntentoPorSocio = historial
            .GroupBy(n => n.SocioId)
            .ToDictionary(g => g.Key, g => g.First());

        var modelo = new NotificacionesMoraViewModel
        {
            FechaCorte = fechaCorte,
            TotalEnAlerta = alertas.Count,
            TotalEnviados = historial.Count(n => n.Estado == "Enviado"),
            TotalFallidos = historial.Count(n => n.Estado == "Fallido"),

            Socios = alertas.Select(a =>
            {
                socios.TryGetValue(a.SocioId, out var socio);
                ultimoIntentoPorSocio.TryGetValue(a.SocioId, out var ultimo);

                return new NotificacionMoraItemViewModel
                {
                    SocioId = a.SocioId,
                    NombreCompleto = $"{a.Nombre} {a.Apellido}",
                    Documento = a.Documento,
                    Correo = socio?.Correo,
                    CuotasVencidasImpagas = a.CuotasVencidasImpagas,
                    CuotasTolerancia = a.CuotasTolerancia,
                    Brecha = a.Brecha,
                    YaEnviado = historial.Any(n =>
                        n.SocioId == a.SocioId &&
                        n.Estado == "Enviado"),
                    EstadoUltimoIntento = ultimo?.Estado,
                    DetalleError = ultimo?.DetalleError
                };
            }).ToList()
        };

        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Enviar(
        int socioId,
        CancellationToken cancellationToken)
    {
        // Se vuelve a consultar la vista: no confiamos en los datos
        // que pudiera enviar el navegador.
        var alerta = await _context.AlertasMora
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.SocioId == socioId);

        if (alerta == null)
        {
            TempData["Error"] = "El socio ya no se encuentra en situación de mora.";
            return RedirectToAction(nameof(Index));
        }

        var socio = await _context.Socios
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == socioId);

        if (socio == null || string.IsNullOrWhiteSpace(socio.Correo))
        {
            TempData["Error"] = "El socio no tiene un correo registrado.";
            return RedirectToAction(nameof(Index));
        }

        var fechaCorte = DateTime.SpecifyKind(
            alerta.FechaCorte.Date, DateTimeKind.Utc);

        var yaEnviado = await _context.NotificacionesMora
            .AnyAsync(n =>
                n.SocioId == socioId &&
                n.FechaCorte == fechaCorte &&
                n.Estado == "Enviado");

        if (yaEnviado)
        {
            TempData["Error"] = "Ya se envió correctamente una notificación a este socio para esta fecha de corte.";
            return RedirectToAction(nameof(Index));
        }

        var notificacion = new NotificacionMora
        {
            SocioId = socioId,
            FechaCorte = fechaCorte,
            FechaIntento = DateTime.UtcNow,
            Destinatario = socio.Correo,
            CuotasVencidasImpagas = alerta.CuotasVencidasImpagas,
            CuotasTolerancia = alerta.CuotasTolerancia,
            Brecha = alerta.Brecha,
            Estado = "Pendiente"
        };

        _context.NotificacionesMora.Add(notificacion);
        await _context.SaveChangesAsync(cancellationToken);

        try
        {
            var nombre = HtmlEncoder.Default.Encode(
                $"{socio.Nombre} {socio.Apellido}");

            var correo = HtmlEncoder.Default.Encode(socio.Correo);

            var asunto = "Aviso de cuotas vencidas - Club Deportivo";

            var contenido = $"""
                <div style="font-family:Arial,sans-serif;max-width:600px;margin:auto;color:#333;">
                    <h2 style="color:#8b3d70;">Club Deportivo</h2>
                    <p>Estimado/a <strong>{nombre}</strong>:</p>
                    <p>Te informamos que, según nuestros registros al
                    <strong>{alerta.FechaCorte:dd/MM/yyyy}</strong>,
                    tienes cuotas vencidas que superan tu límite de tolerancia.</p>

                    <table style="border-collapse:collapse;width:100%;">
                        <tr>
                            <td style="padding:10px;border:1px solid #ddd;">Cuotas vencidas impagas</td>
                            <td style="padding:10px;border:1px solid #ddd;"><strong>{alerta.CuotasVencidasImpagas}</strong></td>
                        </tr>
                        <tr>
                            <td style="padding:10px;border:1px solid #ddd;">Tolerancia permitida</td>
                            <td style="padding:10px;border:1px solid #ddd;"><strong>{alerta.CuotasTolerancia}</strong></td>
                        </tr>
                        <tr>
                            <td style="padding:10px;border:1px solid #ddd;">Brecha</td>
                            <td style="padding:10px;border:1px solid #ddd;"><strong>{alerta.Brecha}</strong></td>
                        </tr>
                    </table>

                    <p>Te recomendamos comunicarte con la administración del club
                    para regularizar tu situación.</p>

                    <p>Atentamente,<br><strong>Administración del Club Deportivo</strong></p>
                </div>
                """;

            await _emailService.EnviarAsync(
                socio.Correo,
                asunto,
                contenido,
                cancellationToken);

            notificacion.Estado = "Enviado";
            notificacion.DetalleError = null;
            notificacion.FechaIntento = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            TempData["Exito"] = $"Notificación enviada correctamente a {socio.Correo}.";
        }
        catch (Exception ex)
        {
            notificacion.Estado = "Fallido";
            notificacion.DetalleError = ex.Message.Length > 2000
                ? ex.Message[..2000]
                : ex.Message;

            await _context.SaveChangesAsync(cancellationToken);

            TempData["Error"] = "Brevo no pudo enviar el correo. Puedes revisar el error e intentar nuevamente.";
        }

        return RedirectToAction(nameof(Index));
    }
}

