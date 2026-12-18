using System.Collections.Frozen;

namespace Portfolio.Components.Shared;

/// <summary>
/// Logo aus dem Sprite (wwwroot/img/tech-sprite.svg) plus Markenfarbe für Hover-Effekte.
/// <paramref name="IsWordmark"/>: Schriftzug-Logo (.NET, AWS) — in Chips redundant zum Text, daher dort ausgeblendet.
/// </summary>
public sealed record TechLogoInfo(string SpriteId, string BrandColor, bool IsWordmark = false);

/// <summary>
/// Ordnet die in <c>SiteContent</c> verwendeten Technologie-Namen einem Logo zu.
/// Technologien ohne Eintrag (z.B. YARP, Scrum) erscheinen als Chip ohne Logo bzw. Monogramm.
/// Markenfarben sehr dunkler Logos (GitHub, MCP …) fallen auf die Theme-Überschriftfarbe zurück.
/// </summary>
public static class TechLogos
{
    private const string Heading = "var(--heading)";

    private static readonly TechLogoInfo DotNet = new("dotnet", "#8e6cf5", IsWordmark: true);
    private static readonly TechLogoInfo Blazor = new("blazor", "#8e6cf5");
    private static readonly TechLogoInfo Azure = new("azure", "#3b9cf6");
    private static readonly TechLogoInfo Aws = new("aws", "#ff9900", IsWordmark: true);
    private static readonly TechLogoInfo Java = new("java", "#f89820");
    private static readonly TechLogoInfo Vue = new("vue", "#42b883");
    private static readonly TechLogoInfo Mcp = new("mcp", Heading);

    private static readonly FrozenDictionary<string, TechLogoInfo> Map = new Dictionary<string, TechLogoInfo>(StringComparer.OrdinalIgnoreCase)
    {
        ["C#"] = new("csharp", "#a179dc"),
        [".NET"] = DotNet,
        [".NET 4.8 – 10"] = DotNet,
        [".NET 9"] = DotNet,
        [".NET 10"] = DotNet,
        [".NET MAUI"] = DotNet,
        [".NET Aspire"] = DotNet,
        ["Blazor"] = Blazor,
        ["Blazor WASM"] = Blazor,
        ["MudBlazor"] = Blazor,
        ["Java"] = Java,
        ["Java 17"] = Java,
        ["Java EE"] = Java,
        ["Payara"] = Java,
        ["VueJs"] = Vue,
        ["HTML/CSS"] = new("html5", "#e34f26"),
        ["Azure"] = Azure,
        ["Azure Service Bus"] = Azure,
        ["Azure Container Apps"] = Azure,
        ["Azure OpenAI"] = Azure,
        ["AWS"] = Aws,
        ["AWS Textract"] = Aws,
        ["AWS S3"] = Aws,
        ["Docker"] = new("docker", "#2496ed"),
        ["GitHub Actions"] = new("githubactions", "#2088ff"),
        ["GitHub"] = new("github", Heading),
        ["Git"] = new("git", "#f05032"),
        ["PostgreSQL"] = new("postgresql", "#6b8dff"),
        ["Redis"] = new("redis", "#ff4438"),
        ["Auth0"] = new("auth0", "#eb5424"),
        ["OpenTelemetry"] = new("opentelemetry", "#f5a800"),
        ["Claude Code"] = new("claude", "#d97757"),
        ["GitHub Copilot"] = new("copilot", Heading),
        ["MCP"] = Mcp,
        ["MCP (Model Context Protocol)"] = Mcp,
    }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    public static TechLogoInfo? Find(string tech) => Map.GetValueOrDefault(tech);

    /// <summary>Logos für den Marquee und den Hero-Orbit (Reihenfolge = Anzeige).</summary>
    public static readonly IReadOnlyList<(string Name, TechLogoInfo Logo)> Showcase =
    [
        (".NET", DotNet),
        ("C#", Map["C#"]),
        ("Azure", Azure),
        ("Blazor", Blazor),
        ("Docker", Map["Docker"]),
        ("GitHub Actions", Map["GitHub Actions"]),
        ("PostgreSQL", Map["PostgreSQL"]),
        ("Redis", Map["Redis"]),
        ("AWS", Aws),
        ("Java", Java),
        ("Vue.js", Vue),
        ("Claude Code", Map["Claude Code"]),
        ("GitHub Copilot", Map["GitHub Copilot"]),
        ("MCP", Mcp),
        ("OpenTelemetry", Map["OpenTelemetry"]),
        ("Auth0", Map["Auth0"]),
        ("Git", Map["Git"]),
    ];
}
