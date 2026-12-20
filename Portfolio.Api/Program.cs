using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Portfolio.Api.Contact;

var builder = FunctionsApplication.CreateBuilder(args);

// Singletons: Anfragelimit und verbrauchte Aufgaben leben im Arbeitsspeicher der Instanz.
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton(ContactOptions.FromConfiguration(builder.Configuration));
builder.Services.AddSingleton<ChallengeService>();
builder.Services.AddSingleton<RateLimiter>();
builder.Services.AddSingleton<IContactMailer, SmtpContactMailer>();
builder.Services.AddSingleton<ContactService>();

await builder.Build().RunAsync();
