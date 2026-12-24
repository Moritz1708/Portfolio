using System.Collections.Concurrent;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Portfolio.Api.Contact;

/// <summary>Rechenaufgabe für den Browser: gesucht ist die Zahl, für die SHA-256("salt:zahl") = Hash gilt.</summary>
public sealed record Challenge(string Salt, long IssuedAt, string Hash, int MaxNumber, string Signature);

/// <summary>Vom Browser zurückgeschickte Aufgabe samt gefundener Zahl.</summary>
public sealed record ChallengeSolution(string? Salt, long IssuedAt, string? Hash, string? Signature, int Number);

/// <summary>
/// Signierte Einmal-Aufgaben (Proof of Work) statt eines CAPTCHA-Dienstes. Der Server merkt sich
/// ausgegebene Aufgaben nicht: Die HMAC-Signatur beweist, dass sie von ihm stammen.
/// </summary>
public sealed class ChallengeService(ContactOptions options, TimeProvider time)
{
    /// <summary>Im Mittel wird die Hälfte davon durchprobiert: einmal kaum spürbar, für Massenversand teuer.</summary>
    public const int MaxNumber = 100_000;

    /// <summary>Schneller füllt kein Mensch das Formular aus. Der Browser wartet den Rest selbst ab.</summary>
    public static readonly TimeSpan MinAge = TimeSpan.FromSeconds(3);

    public static readonly TimeSpan MaxAge = TimeSpan.FromHours(1);

    private readonly byte[] _key = Encoding.UTF8.GetBytes(options.SigningKey);
    private readonly ConcurrentDictionary<string, DateTimeOffset> _used = new();

    public Challenge Create()
    {
        var salt = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(16));
        var issuedAt = time.GetUtcNow().ToUnixTimeMilliseconds();
        var hash = Hash(salt, RandomNumberGenerator.GetInt32(MaxNumber + 1));
        return new Challenge(salt, issuedAt, hash, MaxNumber, Sign(salt, issuedAt, hash));
    }

    /// <summary>Prüft Signatur, Alter und Lösung, ohne die Aufgabe zu verbrauchen.</summary>
    public bool IsValid(ChallengeSolution? solution)
    {
        if (solution is not { Salt: { } salt, Hash: { } hash, Signature: { } signature })
        {
            return false;
        }

        // Erst die Signatur: Danach sind Salt, Hash und Zeitstempel nachweislich vom Server.
        if (!FixedTimeEquals(signature, Sign(salt, solution.IssuedAt, hash)))
        {
            return false;
        }

        var age = time.GetUtcNow() - DateTimeOffset.FromUnixTimeMilliseconds(solution.IssuedAt);
        return age >= MinAge && age <= MaxAge && FixedTimeEquals(hash, Hash(salt, solution.Number));
    }

    /// <summary>Verbraucht eine gültige Aufgabe; false, wenn sie schon einmal verwendet wurde.</summary>
    public bool TryConsume(ChallengeSolution solution)
    {
        var now = time.GetUtcNow();
        foreach (var (signature, expires) in _used)
        {
            if (expires < now)
            {
                _used.TryRemove(signature, out _);
            }
        }

        return _used.TryAdd(solution.Signature!, now + MaxAge);
    }

    internal static string Hash(string salt, int number) =>
        Convert.ToHexStringLower(SHA256.HashData(
            Encoding.UTF8.GetBytes(string.Create(CultureInfo.InvariantCulture, $"{salt}:{number}"))));

    private string Sign(string salt, long issuedAt, string hash) =>
        Convert.ToHexStringLower(HMACSHA256.HashData(
            _key, Encoding.UTF8.GetBytes(string.Create(CultureInfo.InvariantCulture, $"{salt}.{issuedAt}.{hash}"))));

    private static bool FixedTimeEquals(string a, string b) =>
        CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));
}
