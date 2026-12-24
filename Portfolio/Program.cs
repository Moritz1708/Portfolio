using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;
using Portfolio;
using Portfolio.Data;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

var host = builder.Build();

// Die Sprache steht schon fest: Das Inline-Script in index.html hat die gespeicherte Wahl oder
// die Browsersprache in <html lang> eingetragen.
var js = host.Services.GetRequiredService<IJSRuntime>();
SiteContent.SetLanguage(await js.InvokeAsync<string?>("document.documentElement.getAttribute", "lang") == "en");

await host.RunAsync();
