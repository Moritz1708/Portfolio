using System.Globalization;
using System.Text.RegularExpressions;

namespace Portfolio.Data;

/// <summary>
/// Der Bereich „Wissen": alle Dateien aus <c>wwwroot/downloads</c>.
/// </summary>
/// <remarks>
/// <para>
/// Eine Datei in den Ordner legen genügt. Titel, Art und Datum kommen dann aus dem Dateinamen, zum
/// Beispiel <c>2027-03 Cloud-Kosten im Griff.pptx</c>. Größe und Format ermittelt der Build
/// (<c>build/Downloads.targets</c>).
/// </para>
/// <para>
/// Wer mehr angeben will, ergänzt unten in <see cref="Details"/> einen Eintrag: zweisprachiger Titel,
/// Beschreibung, Sprache, Seitenzahl. Alles außer dem Dateinamen ist freiwillig.
/// </para>
/// </remarks>
public static partial class Library
{
    private static readonly DocumentDetails[] Details =
    [
        new("OrderSphere-Architecture-Decisions.pdf")
        {
            Title = new("Architekturentscheidungen in OrderSphere", "Architecture decisions in OrderSphere"),
            Description = new(
                "Zwölf Entscheidungen mit Kontext, Folgen und verworfenen Alternativen, vom Result-Typ bis zur Mandantenfähigkeit.",
                "Twelve decisions with context, consequences and rejected alternatives, from the result type to multi-tenancy."),
            Language = DocumentLanguage.English,
            Date = new(2026, 9, 15),
            Pages = 21,
            Project = "ordersphere",
        },
    ];

    /// <summary>Alle Dokumente, neueste zuerst; ohne Datum am Ende.</summary>
    public static IReadOnlyList<LibraryDocument> Documents { get; } =
    [
        .. Files
            .Select(file => new LibraryDocument(
                file.Name, file.Size, Details.FirstOrDefault(d => d.File == file.Name) ?? new DocumentDetails(file.Name)))
            .OrderByDescending(document => document.Date)
            .ThenBy(document => document.File, StringComparer.Ordinal),
    ];

    /// <summary>Das neueste Dokument zu einem Projekt aus <see cref="Content.FeaturedProjects"/>.</summary>
    public static LibraryDocument? ForProject(string slug) => Documents.FirstOrDefault(d => d.Project == slug);
}

/// <summary>Freiwillige Angaben zu einer Datei in <c>wwwroot/downloads</c>.</summary>
public sealed record DocumentDetails(string File)
{
    public Translated? Title { get; init; }

    public Translated? Description { get; init; }

    /// <summary>Nur nötig, wenn die Dateiendung nicht passt, etwa bei einer Präsentation als PDF.</summary>
    public DocumentKind? Kind { get; init; }

    /// <summary>Sprache des Dokuments, nicht der Beschreibung.</summary>
    public DocumentLanguage? Language { get; init; }

    public DateOnly? Date { get; init; }

    public int? Pages { get; init; }

    /// <summary>Slug eines Projekts; dessen Seite verlinkt dann auf das Dokument.</summary>
    public string? Project { get; init; }
}

public enum DocumentKind
{
    Document,
    Presentation,
}

public enum DocumentLanguage
{
    German,
    English,
}

/// <summary>Text in beiden Sprachen der Seite; mit nur einem Wert gilt er für beide.</summary>
public sealed record Translated(string German, string? English = null)
{
    public override string ToString() => SiteContent.IsEnglish ? English ?? German : German;
}

/// <summary>Ein Dokument, wie die Seite es zeigt: Datei plus Angaben, Fehlendes aus dem Dateinamen abgeleitet.</summary>
public sealed partial class LibraryDocument
{
    private static readonly string[] PresentationFormats = ["PPT", "PPTX", "PPS", "PPSX", "ODP", "KEY"];

    private readonly long _size;

    public LibraryDocument(string file, long size, DocumentDetails details)
    {
        var name = Path.GetFileNameWithoutExtension(file);
        var dated = DatePrefix().Match(name);
        if (dated.Success)
        {
            name = dated.Groups["title"].Value;
        }

        File = file;
        Format = Path.GetExtension(file).TrimStart('.').ToUpperInvariant();
        Id = NonWord().Replace(file.ToLowerInvariant(), "-").Trim('-');
        Kind = details.Kind ?? (PresentationFormats.Contains(Format) ? DocumentKind.Presentation : DocumentKind.Document);

        // „Mein-Vortrag" und „Mein_Vortrag" werden „Mein Vortrag"; stehen schon Leerzeichen da, bleiben Bindestriche.
        Title = details.Title ?? new Translated(name.Contains(' ') ? name : name.Replace('-', ' ').Replace('_', ' '));
        Description = details.Description;
        Language = details.Language;
        Date = details.Date ?? (dated.Success ? ParseDate(dated.Groups["date"].Value) : null);
        Pages = details.Pages;
        Project = details.Project;
        _size = size;
    }

    public string File { get; }

    /// <summary>Sprungmarke auf der Seite /wissen.</summary>
    public string Id { get; }

    public string Format { get; }

    public DocumentKind Kind { get; }

    public Translated Title { get; }

    public Translated? Description { get; }

    public DocumentLanguage? Language { get; }

    public DateOnly? Date { get; }

    public int? Pages { get; }

    public string? Project { get; }

    public string Url => "downloads/" + Uri.EscapeDataString(File);

    /// <summary>PDFs zeigt jeder Browser selbst an; alles andere wird nur heruntergeladen.</summary>
    public bool OpensInBrowser => Format == "PDF";

    /// <summary>Größe in der Schreibweise der gewählten Sprache, z.B. „1,4 MB".</summary>
    public string Size
    {
        get
        {
            var text = _size < 1_000_000
                ? $"{Math.Max(1, Math.Round(_size / 1000.0)):0} KB"
                : string.Create(CultureInfo.InvariantCulture, $"{_size / 1_000_000.0:0.#} MB");
            return SiteContent.IsEnglish ? text : text.Replace('.', ',');
        }
    }

    private static DateOnly? ParseDate(string text) =>
        DateOnly.TryParseExact(text.Length == 7 ? text + "-01" : text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : null;

    [GeneratedRegex(@"^(?<date>\d{4}-\d{2}(-\d{2})?)[ _-]+(?<title>.+)$")]
    private static partial Regex DatePrefix();

    [GeneratedRegex(@"[^\p{L}\p{N}]+")]
    private static partial Regex NonWord();
}
