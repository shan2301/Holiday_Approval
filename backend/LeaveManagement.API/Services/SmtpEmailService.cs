using System.Net;
using System.Net.Mail;
using LeaveManagement.API.Configuration;
using LeaveManagement.API.Interfaces;
using Microsoft.Extensions.Options;

namespace LeaveManagement.API.Services;

public class SmtpEmailService : IEmailService
{
    private readonly EmailSettings _settings;

    public SmtpEmailService(
        IOptions<EmailSettings> settings)
    {
        _settings = settings.Value;
    }

    public async Task SendAsync(
        string to,
        string subject,
        string htmlBody)
    {
        using var client = new SmtpClient(
            _settings.SmtpHost,
            _settings.SmtpPort)
        {
            Credentials = new NetworkCredential(
                _settings.SmtpUsername,
                _settings.SmtpPassword),
            EnableSsl = _settings.UseSsl
        };

        using var message = new MailMessage
        {
            From = new MailAddress(
                _settings.FromEmail,
                _settings.FromName),
            Subject = subject,
            Body = htmlBody,
            IsBodyHtml = true
        };

        message.To.Add(to);

        await client.SendMailAsync(message);
    }
}
