using LeaveManagement.API.Configuration;
using LeaveManagement.API.Interfaces;
using Microsoft.Extensions.Options;

namespace LeaveManagement.API.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly SmtpEmailService _smtpEmailService;
    private readonly SendGridEmailService _sendGridEmailService;
    private readonly ILogger<EmailService> _logger;

    public EmailService(
        IOptions<EmailSettings> settings,
        SmtpEmailService smtpEmailService,
        SendGridEmailService sendGridEmailService,
        ILogger<EmailService> logger)
    {
        _settings = settings.Value;
        _smtpEmailService = smtpEmailService;
        _sendGridEmailService = sendGridEmailService;
        _logger = logger;
    }

    public async Task SendAsync(
        string to,
        string subject,
        string htmlBody)
    {
        if (!_settings.Enabled)
        {
            _logger.LogInformation(
                "Email disabled. Skipping message to {Recipient}: {Subject}",
                to,
                subject);

            return;
        }

        if (string.IsNullOrWhiteSpace(to))
        {
            _logger.LogWarning(
                "Skipping email with empty recipient: {Subject}",
                subject);

            return;
        }

        var provider = _settings.Provider
            .Trim();

        if (provider.Equals(
                "SendGrid",
                StringComparison.OrdinalIgnoreCase))
        {
            await _sendGridEmailService.SendAsync(
                to,
                subject,
                htmlBody);

            return;
        }

        await _smtpEmailService.SendAsync(
            to,
            subject,
            htmlBody);
    }
}
