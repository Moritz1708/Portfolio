using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Portfolio.Api.Contact;

public interface IContactMailer
{
    Task SendAsync(ContactMessage message, CancellationToken cancellationToken);
}

/// <summary>Verschickt die Nachricht als reinen Text über das eigene Postfach (nur verschlüsselt).</summary>
public sealed class SmtpContactMailer(ContactOptions options) : IContactMailer
{
    private const int ImplicitTlsPort = 465;

    public async Task SendAsync(ContactMessage message, CancellationToken cancellationToken)
    {
        using var client = new SmtpClient { Timeout = 15_000 };
        await client.ConnectAsync(
            options.SmtpHost,
            options.SmtpPort,
            options.SmtpPort == ImplicitTlsPort ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls,
            cancellationToken);
        await client.AuthenticateAsync(options.SmtpUser, options.SmtpPassword, cancellationToken);
        await client.SendAsync(new SendRequest(CreateMail(message, options)), cancellationToken);
        await client.DisconnectAsync(quit: true, cancellationToken);
    }

    /// <summary>
    /// Absender ist immer das eigene Postfach, Empfänger immer der konfigurierte. Die Adresse des
    /// Besuchers steht nur in Reply-To, damit SPF/DMARC stimmen und das Formular kein offenes Relay ist.
    /// </summary>
    internal static MimeMessage CreateMail(ContactMessage message, ContactOptions options)
    {
        var mail = new MimeMessage();
        mail.From.Add(new MailboxAddress("Kontaktformular", options.SmtpUser));
        mail.To.Add(MailboxAddress.Parse(options.Recipient));
        mail.ReplyTo.Add(new MailboxAddress(message.Name, message.Email));
        mail.Subject = $"Kontaktanfrage von {message.Name}";
        mail.Body = new TextPart("plain")
        {
            Text = $"""
                Name: {message.Name}
                E-Mail: {message.Email}

                {message.Message}
                """,
        };
        return mail;
    }
}
