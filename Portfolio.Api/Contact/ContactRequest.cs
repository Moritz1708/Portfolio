using System.Text.RegularExpressions;
using MimeKit;

namespace Portfolio.Api.Contact;

/// <summary>
/// Inhalt des Formulars. <paramref name="Homepage"/> ist das unsichtbare Köderfeld: Menschen
/// sehen es nicht, einfache Bots füllen es aus.
/// </summary>
public sealed record ContactRequest(
    string? Name,
    string? Email,
    string? Message,
    string? Homepage,
    ChallengeSolution? Challenge);

/// <summary>Geprüfte und bereinigte Nachricht.</summary>
public sealed record ContactMessage(string Name, string Email, string Message);

/// <summary>Serverseitige Prüfung; dieselben Grenzen gelten im Formular (Portfolio/Components/ContactForm.razor).</summary>
public static partial class ContactValidator
{
    public const int MaxName = 100;
    public const int MaxEmail = 254;
    public const int MinMessage = 10;
    public const int MaxMessage = 5000;
    public const int MaxLinks = 2;

    /// <summary>Liefert den Ablehnungsgrund oder null, wenn die Nachricht in Ordnung ist.</summary>
    public static ContactResult? Validate(ContactRequest request, out ContactMessage message)
    {
        message = new ContactMessage(
            request.Name?.Trim() ?? "",
            request.Email?.Trim() ?? "",
            request.Message?.Trim() ?? "");

        if (message.Name.Length is 0 or > MaxName
            || message.Name.Any(char.IsControl)
            || !IsEmail(message.Email)
            || message.Message.Length is < MinMessage or > MaxMessage)
        {
            return ContactResult.Invalid;
        }

        return Link().Count(message.Message) > MaxLinks || Link().IsMatch(message.Name)
            ? ContactResult.TooManyLinks
            : null;
    }

    private static bool IsEmail(string value) =>
        value.Length is > 0 and <= MaxEmail
        && Email().IsMatch(value)
        && MailboxAddress.TryParse(value, out _);

    // Genau eine Adresse: keine Leerzeichen, Steuerzeichen, Listen oder Anzeigenamen.
    [GeneratedRegex(@"^[^\s@<>(),;:""\\\p{C}]+@[^\s@<>(),;:""\\\p{C}]+\.[^\s@<>(),;:""\\\p{C}.]{2,}\z", RegexOptions.CultureInvariant)]
    private static partial Regex Email();

    [GeneratedRegex(@"(?:https?://|www\.)\S+", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex Link();
}
