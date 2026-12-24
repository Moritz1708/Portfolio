using System.Text;
using Microsoft.Extensions.Configuration;

namespace Portfolio.Api.Contact;

/// <summary>
/// Einstellungen des Kontaktformulars. Sie stehen nur in den Umgebungsvariablen der
/// Static Web App, nie im Repository — insbesondere die Empfängeradresse.
/// </summary>
public sealed record ContactOptions(
    string SmtpHost,
    int SmtpPort,
    string SmtpUser,
    string SmtpPassword,
    string Recipient,
    string SigningKey)
{
    private const int MinSigningKeyBytes = 32;

    /// <summary>False, solange Zugangsdaten oder ein ausreichend langer Schlüssel fehlen; das Formular meldet sich dann ab.</summary>
    public bool IsComplete =>
        SmtpHost.Length > 0 && SmtpUser.Length > 0 && SmtpPassword.Length > 0 && Recipient.Length > 0
        && Encoding.UTF8.GetByteCount(SigningKey) >= MinSigningKeyBytes;

    public static ContactOptions FromConfiguration(IConfiguration configuration)
    {
        var user = Read("CONTACT_SMTP_USER", "");
        return new ContactOptions(
            SmtpHost: Read("CONTACT_SMTP_HOST", "smtp.ionos.de"),
            SmtpPort: int.TryParse(configuration["CONTACT_SMTP_PORT"], out var port) ? port : 587,
            SmtpUser: user,
            SmtpPassword: configuration["CONTACT_SMTP_PASSWORD"] ?? "",
            Recipient: Read("CONTACT_TO", user),
            SigningKey: Read("CONTACT_SIGNING_KEY", ""));

        string Read(string key, string fallback) =>
            configuration[key]?.Trim() is { Length: > 0 } value ? value : fallback;
    }

    // Verhindert, dass Passwort oder Schlüssel über ein versehentliches Logging des Records austreten.
    public override string ToString() => $"{nameof(ContactOptions)} {{ IsComplete = {IsComplete} }}";
}
