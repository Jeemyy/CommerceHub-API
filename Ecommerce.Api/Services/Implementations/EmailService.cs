using Ecommerce.Api.Services.Interfaces;
namespace Ecommerce.Api.Services.Implementations;
public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _log;
    public EmailService(ILogger<EmailService> log) { _log = log; }
    public Task SendAsync(string to, string subject, string body)
    {
        // Mock: log instead of sending. Wire up SmtpClient in production.
        _log.LogInformation("EMAIL -> {To} | {Subject}\n{Body}", to, subject, body);
        return Task.CompletedTask;
    }
}
