using Microsoft.Extensions.Logging;

namespace Portfolio.Api.Contact;

public enum ContactResult
{
    Sent,
    Invalid,
    TooManyLinks,
    Rejected,
    RateLimited,
    Unavailable,
}

/// <summary>Ablauf einer Formularanfrage. Inhalte und Adressen werden bewusst nicht protokolliert.</summary>
public sealed class ContactService(
    ContactOptions options,
    ChallengeService challenges,
    RateLimiter limiter,
    IContactMailer mailer,
    ILogger<ContactService> logger)
{
    public Challenge? CreateChallenge() => options.IsComplete ? challenges.Create() : null;

    public async Task<ContactResult> SubmitAsync(ContactRequest request, string? client, CancellationToken cancellationToken)
    {
        if (!options.IsComplete)
        {
            logger.LogError("Kontaktformular ist nicht konfiguriert (CONTACT_*-Einstellungen fehlen).");
            return ContactResult.Unavailable;
        }

        // Ablehnen statt stillschweigend verwerfen: Füllt ein Passwortmanager das Feld aus,
        // erfährt der Mensch, dass seine Nachricht nicht angekommen ist.
        if (!string.IsNullOrEmpty(request.Homepage))
        {
            return Reject("Köderfeld ausgefüllt");
        }

        if (ContactValidator.Validate(request, out var message) is { } error)
        {
            return error;
        }

        if (!challenges.IsValid(request.Challenge))
        {
            return Reject("Rechenaufgabe ungültig, zu schnell oder abgelaufen");
        }

        if (!limiter.TryAcquire(client))
        {
            logger.LogWarning("Kontaktanfrage abgelehnt: Anfragelimit erreicht.");
            return ContactResult.RateLimited;
        }

        if (!challenges.TryConsume(request.Challenge!))
        {
            return Reject("Rechenaufgabe bereits verwendet");
        }

        try
        {
            await mailer.SendAsync(message, cancellationToken);
            return ContactResult.Sent;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Nur den Typ: Antworten des Mailservers können Adressen enthalten.
            logger.LogError("Versand der Kontaktanfrage fehlgeschlagen: {ExceptionType}", ex.GetType().Name);
            return ContactResult.Unavailable;
        }
    }

    private ContactResult Reject(string reason)
    {
        logger.LogInformation("Kontaktanfrage abgelehnt: {Reason}", reason);
        return ContactResult.Rejected;
    }
}
