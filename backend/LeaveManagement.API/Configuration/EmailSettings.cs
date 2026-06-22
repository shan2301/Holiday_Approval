namespace LeaveManagement.API.Configuration;

public class EmailSettings
{
    public bool Enabled { get; set; }

    public string Provider { get; set; } = "Smtp";

    public string FromEmail { get; set; } = string.Empty;

    public string FromName { get; set; } = "Leave Management";

    public string FrontendBaseUrl { get; set; }
        = "http://localhost:4200";

    public string SmtpHost { get; set; } = string.Empty;

    public int SmtpPort { get; set; } = 587;

    public string SmtpUsername { get; set; } = string.Empty;

    public string SmtpPassword { get; set; } = string.Empty;

    public bool UseSsl { get; set; } = true;

    public string SendGridApiKey { get; set; } = string.Empty;
}
