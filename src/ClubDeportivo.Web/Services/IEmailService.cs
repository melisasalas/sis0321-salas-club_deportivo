
namespace ClubDeportivo.Web.Services;

public interface IEmailService
{
    Task EnviarAsync(
        string destinatario,
        string asunto,
        string contenidoHtml,
        CancellationToken cancellationToken = default);
}
