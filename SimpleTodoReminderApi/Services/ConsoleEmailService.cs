using Microsoft.Extensions.Logging;

namespace SimpleTodoReminderApi.Services;

public class ConsoleEmailService : IEmailService
{
    private readonly ILogger<ConsoleEmailService> _logger;

    public ConsoleEmailService(ILogger<ConsoleEmailService> logger)
    {
        _logger = logger;
    }

    public Task SendEmailAsync(string toEmail, string subject, string body)
    {
        _logger.LogInformation("FAKE EMAIL GONDERILDI");
        _logger.LogInformation("To: {To}", toEmail);
        _logger.LogInformation("Subject: {Subject}", subject);
        _logger.LogInformation("Body: {Body}", body);

        return Task.CompletedTask;
    }
}