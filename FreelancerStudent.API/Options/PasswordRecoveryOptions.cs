using System.Net.Mail;

namespace FreelancerStudent.API.Options;

public sealed class PasswordRecoveryOptions
{
    public int TokenLifetimeMinutes { get; set; } = 10;
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public bool EnableStartTls { get; set; } = true;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string SenderEmail { get; set; } = string.Empty;
    public string SenderName { get; set; } = "FreelancerStudent";

    public bool IsConfigured(bool development) =>
        TokenLifetimeMinutes is >= 1 and <= 60 &&
        !string.IsNullOrWhiteSpace(Host) && Port is >= 1 and <= 65535 &&
        MailAddress.TryCreate(SenderEmail, out var sender) && sender.Address == SenderEmail &&
        ((EnableStartTls && !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password)) ||
            (development && (Host is "localhost" or "127.0.0.1" or "::1") &&
                string.IsNullOrEmpty(Username) && string.IsNullOrEmpty(Password)));
}
