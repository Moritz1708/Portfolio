using System.Net;
using System.Net.Sockets;

namespace Portfolio.Api.Contact;

/// <summary>
/// Begrenzt versendete Nachrichten pro Absender und insgesamt. Gezählt wird im Arbeitsspeicher,
/// also je Instanz und bis zu deren Neustart. Die Absenderadresse stammt aus einem Header, den
/// Clients vorbelegen können; die Obergrenze für das Postfach ist deshalb das Gesamtlimit.
/// </summary>
public sealed class RateLimiter(TimeProvider time)
{
    public const int MaxPerClient = 3;
    public const int MaxTotal = 20;
    public static readonly TimeSpan Window = TimeSpan.FromHours(1);

    private readonly Lock _lock = new();
    private readonly List<(string? Client, DateTimeOffset At)> _accepted = [];

    public bool TryAcquire(string? client)
    {
        lock (_lock)
        {
            var now = time.GetUtcNow();
            _accepted.RemoveAll(entry => now - entry.At >= Window);

            if (_accepted.Count >= MaxTotal
                || (client is not null && _accepted.Count(entry => entry.Client == client) >= MaxPerClient))
            {
                return false;
            }

            _accepted.Add((client, now));
            return true;
        }
    }

    /// <summary>Liest die Client-IP aus X-Forwarded-For (ohne Port, IPv6 auf das /64-Netz gekürzt); null, wenn unbekannt.</summary>
    public static string? ClientFrom(string? forwardedFor)
    {
        var first = forwardedFor?.Split(',')[0].Trim();
        if (!IPEndPoint.TryParse(first ?? "", out var endpoint))
        {
            return null;
        }

        var address = endpoint.Address.IsIPv4MappedToIPv6 ? endpoint.Address.MapToIPv4() : endpoint.Address;
        return address.AddressFamily == AddressFamily.InterNetworkV6
            ? Convert.ToHexString(address.GetAddressBytes().AsSpan(0, 8))
            : address.ToString();
    }
}
