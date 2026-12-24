using System.Collections.Frozen;

namespace Portfolio.Components.Shared;

/// <summary>Die Icons der Seite als SVG-Pfade im 24er-Raster, gezeichnet von <see cref="Icon"/>.</summary>
public static class Icons
{
    private static readonly FrozenDictionary<string, string> Paths = new Dictionary<string, string>
    {
        ["arrow-left"] = "M19 12H5M11 6l-6 6 6 6",
        ["arrow-up-right"] = "M7 17 17 7M8 7h9v9",
        ["check"] = "m5 13 4 4L19 7",
        ["download"] = "M12 4v11M6.5 10l5.5 5.5 5.5-5.5M5 20h14",
        ["moon"] = "M20 14.5A8 8 0 1 1 9.5 4a6.5 6.5 0 0 0 10.5 10.5Z",
        ["sun"] = "M16 12a4 4 0 1 1-8 0 4 4 0 0 1 8 0ZM12 2v2M12 20v2M4.9 4.9l1.4 1.4M17.7 17.7l1.4 1.4M2 12h2M20 12h2M4.9 19.1l1.4-1.4M17.7 6.3l1.4-1.4",
    }.ToFrozenDictionary();

    public static string Get(string name) => Paths[name];
}
