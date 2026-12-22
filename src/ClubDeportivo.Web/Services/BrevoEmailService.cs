
using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Text.Json;

namespace ClubDeportivo.Web.Services;

public class BrevoEmailService : IEmailService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public BrevoEmailService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task EnviarAsync(
        string destinatario,
        string asunto,
        string contenidoHtml,
        CancellationToken cancellationToken = default)
    {
        var apiKey = _configuration["Brevo:ApiKey"];
        var senderEmail = _configuration["Brevo:SenderEmail"];
        var senderName = _configuration["Brevo:SenderName"];

        if (string.IsNullOrWhiteSpace(apiKey) ||
            string.IsNullOrWhiteSpace(senderEmail))
        {
            throw new InvalidOperationException(
                "Falta configurar la API key o el remitente de Brevo.");
        }

        var payload = new
        {
            sender = new
            {
                name = senderName ?? "Club Deportivo",
                email = senderEmail
            },
            to = new[]
            {
                new { email = destinatario }
            },
            subject = asunto,
            htmlContent = contenidoHtml
        };

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            "https://api.brevo.com/v3/smtp/email");

        request.Headers.Add("api-key", apiKey);
        request.Headers.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

        request.Content = JsonContent.Create(payload);

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var detalle = await response.Content.ReadAsStringAsync(
                cancellationToken);

            throw new InvalidOperationException(
                $"Brevo rechazó el envío. " +
                $"Código HTTP: {(int)response.StatusCode}. " +
                $"Detalle: {detalle}");
        }
    }
}
