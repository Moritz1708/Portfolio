using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Portfolio.Api.Contact;

namespace Portfolio.Api;

/// <summary>HTTP-Endpunkte des Kontaktformulars, erreichbar unter /api/contact.</summary>
public sealed class ContactFunctions(ContactService service)
{
    /// <summary>Reicht für die längste erlaubte Nachricht, auch wenn jedes Zeichen als \uXXXX kodiert ist.</summary>
    private const int MaxBodyBytes = 40 * 1024;

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    [Function("ContactChallenge")]
    public async Task<HttpResponseData> GetChallenge(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "contact/challenge")] HttpRequestData request,
        CancellationToken cancellationToken) =>
        service.CreateChallenge() is { } challenge
            ? await RespondAsync(request, HttpStatusCode.OK, challenge, cancellationToken)
            : await RespondAsync(request, ContactResult.Unavailable, cancellationToken);

    [Function("ContactSubmit")]
    public async Task<HttpResponseData> Submit(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "contact")] HttpRequestData request,
        CancellationToken cancellationToken)
    {
        // Aktuelle Browser senden Sec-Fetch-Site mit; fremde Seiten dürfen das Formular nicht auslösen.
        if (Header(request, "Sec-Fetch-Site") is { } site && site != "same-origin")
        {
            return await RespondAsync(request, ContactResult.Rejected, cancellationToken);
        }

        if (await ReadBodyAsync(request, cancellationToken) is not { } body)
        {
            return await RespondAsync(request, ContactResult.Invalid, cancellationToken);
        }

        var client = RateLimiter.ClientFrom(Header(request, "X-Forwarded-For"));
        var result = await service.SubmitAsync(body, client, cancellationToken);
        return await RespondAsync(request, result, cancellationToken);
    }

    private static async Task<ContactRequest?> ReadBodyAsync(HttpRequestData request, CancellationToken cancellationToken)
    {
        if (Header(request, "Content-Type")?.StartsWith("application/json", StringComparison.OrdinalIgnoreCase) != true
            || request.Body is null)
        {
            return null;
        }

        var buffer = new byte[MaxBodyBytes + 1];
        var length = await request.Body.ReadAtLeastAsync(buffer, buffer.Length, throwOnEndOfStream: false, cancellationToken);
        if (length > MaxBodyBytes)
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<ContactRequest>(buffer.AsSpan(0, length), Json);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static Task<HttpResponseData> RespondAsync(
        HttpRequestData request, ContactResult result, CancellationToken cancellationToken)
    {
        var (status, code) = result switch
        {
            ContactResult.Sent => (HttpStatusCode.OK, "sent"),
            ContactResult.Invalid => (HttpStatusCode.BadRequest, "invalid"),
            ContactResult.TooManyLinks => (HttpStatusCode.BadRequest, "too_many_links"),
            ContactResult.Rejected => (HttpStatusCode.BadRequest, "rejected"),
            ContactResult.RateLimited => (HttpStatusCode.TooManyRequests, "rate_limited"),
            _ => (HttpStatusCode.ServiceUnavailable, "unavailable"),
        };
        return RespondAsync(request, status, new { result = code }, cancellationToken);
    }

    private static async Task<HttpResponseData> RespondAsync<T>(
        HttpRequestData request, HttpStatusCode status, T body, CancellationToken cancellationToken)
    {
        var response = request.CreateResponse(status);
        response.Headers.Add("Content-Type", "application/json; charset=utf-8");
        response.Headers.Add("Cache-Control", "no-store");
        await response.Body.WriteAsync(JsonSerializer.SerializeToUtf8Bytes(body, Json), cancellationToken);
        return response;
    }

    private static string? Header(HttpRequestData request, string name) =>
        request.Headers.TryGetValues(name, out var values) ? values.FirstOrDefault() : null;
}
