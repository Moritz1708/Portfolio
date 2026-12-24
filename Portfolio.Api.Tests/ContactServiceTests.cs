using Microsoft.Extensions.Logging.Abstractions;
using Portfolio.Api.Contact;

namespace Portfolio.Api.Tests;

public sealed class ContactServiceTests
{
    private static readonly ContactOptions Options = new(
        "smtp.example.com", 587, "form@example.com", "secret", "owner@example.com", new string('k', 32));

    private readonly FakeTime _time = new();
    private readonly FakeMailer _mailer = new();
    private readonly ChallengeService _challenges;
    private readonly ContactService _service;

    public ContactServiceTests()
    {
        _challenges = new ChallengeService(Options, _time);
        _service = CreateService(Options);
    }

    [Fact]
    public async Task Sends_valid_message()
    {
        Assert.Equal(ContactResult.Sent, await Submit(Request()));
        Assert.Equal(
            new ContactMessage("Erika Müller", "erika@example.org", "Guten Tag, ich habe eine Frage."),
            Assert.Single(_mailer.Sent));
    }

    [Fact]
    public async Task Rejects_filled_honeypot() =>
        await AssertNotSent(ContactResult.Rejected, Request() with { Homepage = "https://spam.example" });

    [Fact]
    public async Task Rejects_missing_challenge() =>
        await AssertNotSent(ContactResult.Rejected, Request() with { Challenge = null });

    [Fact]
    public async Task Rejects_wrong_number()
    {
        var solution = Solve();
        await AssertNotSent(ContactResult.Rejected, Request(solution with { Number = solution.Number + 1 }));
    }

    [Fact]
    public async Task Rejects_challenge_not_signed_by_server()
    {
        var foreign = new ChallengeService(Options with { SigningKey = new string('x', 32) }, _time);
        await AssertNotSent(ContactResult.Rejected, Request(Solve(foreign)));
    }

    [Fact]
    public async Task Rejects_manipulated_timestamp()
    {
        var solution = Solve();
        await AssertNotSent(ContactResult.Rejected, Request(solution with { IssuedAt = solution.IssuedAt + 1 }));
        await AssertNotSent(ContactResult.Rejected, Request(solution with { IssuedAt = long.MaxValue }));
    }

    [Fact]
    public async Task Rejects_submission_faster_than_a_human() =>
        await AssertNotSent(ContactResult.Rejected, Request(Solve(age: TimeSpan.FromSeconds(2))));

    [Fact]
    public async Task Rejects_expired_challenge() =>
        await AssertNotSent(ContactResult.Rejected, Request(Solve(age: TimeSpan.FromMinutes(61))));

    [Fact]
    public async Task Accepts_each_challenge_only_once()
    {
        var request = Request();
        Assert.Equal(ContactResult.Sent, await Submit(request));
        Assert.Equal(ContactResult.Rejected, await Submit(request));
        Assert.Single(_mailer.Sent);
    }

    [Fact]
    public async Task Invalid_input_does_not_consume_the_challenge()
    {
        var request = Request();
        Assert.Equal(ContactResult.Invalid, await Submit(request with { Email = "kaputt" }));
        Assert.Equal(ContactResult.Sent, await Submit(request));
    }

    [Fact]
    public async Task Limits_messages_per_client_and_hour()
    {
        for (var i = 0; i < RateLimiter.MaxPerClient; i++)
        {
            Assert.Equal(ContactResult.Sent, await Submit(Request()));
        }

        Assert.Equal(ContactResult.RateLimited, await Submit(Request()));
        Assert.Equal(ContactResult.Sent, await Submit(Request(), "198.51.100.9"));

        _time.Advance(RateLimiter.Window);
        Assert.Equal(ContactResult.Sent, await Submit(Request()));
    }

    [Fact]
    public async Task Limits_total_even_when_client_addresses_are_spoofed()
    {
        for (var i = 0; i < RateLimiter.MaxTotal; i++)
        {
            Assert.Equal(ContactResult.Sent, await Submit(Request(), $"203.0.113.{i}"));
        }

        Assert.Equal(ContactResult.RateLimited, await Submit(Request(), "192.0.2.1"));
        Assert.Equal(RateLimiter.MaxTotal, _mailer.Sent.Count);
    }

    [Fact]
    public async Task Reports_failed_delivery()
    {
        _mailer.Failure = new IOException("smtp down");
        Assert.Equal(ContactResult.Unavailable, await Submit(Request()));
    }

    [Fact]
    public async Task Is_unavailable_without_configuration()
    {
        var service = CreateService(Options with { SigningKey = "zu kurz" });
        Assert.Null(service.CreateChallenge());
        Assert.Equal(
            ContactResult.Unavailable,
            await service.SubmitAsync(Request(), null, TestContext.Current.CancellationToken));
    }

    private ContactService CreateService(ContactOptions options) =>
        new(options, _challenges, new RateLimiter(_time), _mailer, NullLogger<ContactService>.Instance);

    private Task<ContactResult> Submit(ContactRequest request, string client = "192.0.2.10") =>
        _service.SubmitAsync(request, client, TestContext.Current.CancellationToken);

    private async Task AssertNotSent(ContactResult expected, ContactRequest request)
    {
        Assert.Equal(expected, await Submit(request));
        Assert.Empty(_mailer.Sent);
    }

    private ContactRequest Request(ChallengeSolution? solution = null) =>
        new(" Erika Müller ", "erika@example.org", "Guten Tag, ich habe eine Frage.", "", solution ?? Solve());

    /// <summary>Löst eine frische Aufgabe wie der Browser und lässt danach die angegebene Zeit vergehen.</summary>
    private ChallengeSolution Solve(ChallengeService? source = null, TimeSpan? age = null)
    {
        var challenge = (source ?? _challenges).Create();
        var number = Enumerable.Range(0, challenge.MaxNumber + 1)
            .First(n => ChallengeService.Hash(challenge.Salt, n) == challenge.Hash);
        _time.Advance(age ?? TimeSpan.FromSeconds(5));
        return new ChallengeSolution(challenge.Salt, challenge.IssuedAt, challenge.Hash, challenge.Signature, number);
    }

    private sealed class FakeTime : TimeProvider
    {
        private DateTimeOffset _now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

        public override DateTimeOffset GetUtcNow() => _now;

        public void Advance(TimeSpan by) => _now += by;
    }

    private sealed class FakeMailer : IContactMailer
    {
        public List<ContactMessage> Sent { get; } = [];

        public Exception? Failure { get; set; }

        public Task SendAsync(ContactMessage message, CancellationToken cancellationToken)
        {
            if (Failure is not null)
            {
                throw Failure;
            }

            Sent.Add(message);
            return Task.CompletedTask;
        }
    }
}
