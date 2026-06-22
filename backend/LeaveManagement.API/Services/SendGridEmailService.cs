using LeaveManagement.API.Configuration;
using LeaveManagement.API.Interfaces;
using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace LeaveManagement.API.Services;

public class SendGridEmailService : IEmailService
{
    private readonly EmailSettings _settings;

    public SendGridEmailService(
        IOptions<EmailSettings> settings)
    {
        _settings = settings.Value;
    }

    public async Task SendAsync(
        string to,
        string subject,
        string htmlBody)
    {
        var client = new SendGridClient(
            _settings.SendGridApiKey);

        var from = new EmailAddress(
            _settings.FromEmail,
            _settings.FromName);

        var toAddress = new EmailAddress(to);

        var message = MailHelper.CreateSingleEmail(
            from,
            toAddress,
            subject,
            plainTextContent: string.Empty,
            htmlBody);

        var response = await client.SendEmailAsync(message);

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Body.ReadAsStringAsync();

            throw new Exception(
                $"SendGrid failed ({response.StatusCode}): {body}");
        }
    }
}
