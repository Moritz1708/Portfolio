using MimeKit;
using Portfolio.Api.Contact;

namespace Portfolio.Api.Tests;

public sealed class ContactInputTests
{
    private const string Text = "Eine ausreichend lange Nachricht.";

    [Theory]
    [InlineData("a@example.org")]
    [InlineData("vor.nach+tag@sub.example.co.uk")]
    [InlineData("jörg@müller.de")]
    public void Accepts_regular_addresses(string email) => Assert.Null(Validate("Erika", email, Text));

    [Theory]
    [InlineData("")]
    [InlineData("ohne-at.example.org")]
    [InlineData("a@localhost")]
    [InlineData("a@example.org, b@example.org")]
    [InlineData("a@example.org;b@example.org")]
    [InlineData("Erika <a@example.org>")]
    [InlineData("a@example.org\r\nBcc: opfer@example.org")]
    [InlineData("a@exam\nple.org")]
    public void Rejects_broken_or_injected_addresses(string email) =>
        Assert.Equal(ContactResult.Invalid, Validate("Erika", email, Text));

    [Theory]
    [InlineData("", Text)]
    [InlineData("Erika\r\nBcc: opfer@example.org", Text)]
    [InlineData("Erika", "zu kurz")]
    public void Rejects_bad_name_or_message(string name, string message) =>
        Assert.Equal(ContactResult.Invalid, Validate(name, "a@example.org", message));

    [Fact]
    public void Rejects_oversized_fields()
    {
        Assert.Equal(ContactResult.Invalid, Validate(new string('a', 101), "a@example.org", Text));
        Assert.Equal(ContactResult.Invalid, Validate("Erika", "a@example.org", new string('a', 5001)));
    }

    [Fact]
    public void Allows_two_links_but_not_three()
    {
        Assert.Null(Validate("Erika", "a@example.org", "Siehe https://www.example.org und www.example.com"));
        Assert.Equal(
            ContactResult.TooManyLinks,
            Validate("Erika", "a@example.org", "http://a.example http://b.example HTTPS://c.example"));
        Assert.Equal(ContactResult.TooManyLinks, Validate("www.casino.example", "a@example.org", Text));
    }

    [Theory]
    [InlineData("203.0.113.7", "203.0.113.7")]
    [InlineData("203.0.113.7:51234, 10.0.0.1", "203.0.113.7")]
    [InlineData("[2001:db8:1:2:aaaa::1]:443", "20010DB800010002")]
    [InlineData("2001:db8:1:2:bbbb::2", "20010DB800010002")]
    [InlineData("unsinn", null)]
    [InlineData(null, null)]
    public void Reads_client_address(string? header, string? expected) =>
        Assert.Equal(expected, RateLimiter.ClientFrom(header));

    [Fact]
    public void Mail_goes_only_to_the_owner_and_visitor_is_only_reply_to()
    {
        var options = new ContactOptions("smtp.example.com", 587, "form@example.com", "secret", "owner@example.com", "key");
        var mail = SmtpContactMailer.CreateMail(
            new ContactMessage("Erika, <x@evil.example>", "erika@example.org", "<b>Hallo</b>"), options);

        // Über das Drahtformat, damit auch die Kodierung der Kopfzeilen geprüft ist.
        using var stream = new MemoryStream();
        mail.WriteTo(stream, TestContext.Current.CancellationToken);
        stream.Position = 0;
        var parsed = MimeMessage.Load(stream, TestContext.Current.CancellationToken);

        Assert.Equal("owner@example.com", Assert.Single(parsed.To.Mailboxes).Address);
        Assert.Equal("form@example.com", Assert.Single(parsed.From.Mailboxes).Address);
        Assert.Equal("erika@example.org", Assert.Single(parsed.ReplyTo.Mailboxes).Address);
        Assert.Empty(parsed.Cc);
        Assert.Empty(parsed.Bcc);
        Assert.Null(parsed.HtmlBody);
        Assert.Contains("<b>Hallo</b>", parsed.TextBody);
    }

    private static ContactResult? Validate(string name, string email, string message) =>
        ContactValidator.Validate(new ContactRequest(name, email, message, null, null), out _);
}
