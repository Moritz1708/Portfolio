using System.Collections.Frozen;
using System.Text.RegularExpressions;

namespace Portfolio.Components.Shared;

/// <summary>SVG-Definition eines Icons: Kontur-Icons (24er-Raster) oder gefüllte Marken-Icons.</summary>
public sealed record IconDef(string ViewBox, string Body, bool Filled = false);

/// <summary>
/// Zentrale Icon-Registry — ersetzt die früher über mehrere Komponenten verstreuten
/// SVG-Strings (u.a. das mehrfach duplizierte GitHub-Logo). Gerendert über <see cref="Icon"/>.
/// </summary>
public static partial class Icons
{
    private const string Stroke = "0 0 24 24";
    private const string Brand = "0 0 16 16";

    private static readonly FrozenDictionary<string, IconDef> Map = new Dictionary<string, IconDef>
    {
        ["menu"] = new(Stroke, "<path d=\"M4 7h16M4 12h16M4 17h16\"/>"),
        ["search"] = new(Stroke, "<circle cx=\"11\" cy=\"11\" r=\"7\"/><path d=\"m20 20-3.5-3.5\"/>"),
        ["arrow-right"] = new(Stroke, "<path d=\"M5 12h14M13 6l6 6-6 6\"/>"),
        ["arrow-left"] = new(Stroke, "<path d=\"M19 12H5M11 6l-6 6 6 6\"/>"),
        ["arrow-up"] = new(Stroke, "<path d=\"M12 19V5M6 11l6-6 6 6\"/>"),
        ["arrow-up-right"] = new(Stroke, "<path d=\"M7 17 17 7M8 7h9v9\"/>"),
        ["check"] = new(Stroke, "<path d=\"m5 13 4 4L19 7\"/>"),
        ["copy"] = new(Stroke, "<rect x=\"9\" y=\"9\" width=\"11\" height=\"11\" rx=\"2\"/><path d=\"M5 15V6a2 2 0 0 1 2-2h9\"/>"),
        ["mail"] = new(Stroke, "<rect x=\"3\" y=\"5\" width=\"18\" height=\"14\" rx=\"2.5\"/><path d=\"m3.5 7 8.5 6 8.5-6\"/>"),
        ["calendar"] = new(Stroke, "<rect x=\"3\" y=\"5\" width=\"18\" height=\"16\" rx=\"2\"/><path d=\"M3 10h18M8 3v4M16 3v4\"/>"),
        ["users"] = new(Stroke, "<circle cx=\"9\" cy=\"8\" r=\"3.2\"/><path d=\"M2.5 20c0-3.6 2.9-6 6.5-6s6.5 2.4 6.5 6\"/><circle cx=\"17.5\" cy=\"9\" r=\"2.6\"/><path d=\"M15.2 14.3c2.6.4 4.3 2.4 4.3 5.7\"/>"),
        ["layers"] = new(Stroke, "<path d=\"M12 3 2.5 8 12 13l9.5-5L12 3Z\"/><path d=\"M2.5 13 12 18l9.5-5\"/>"),
        ["cloud"] = new(Stroke, "<path d=\"M7 18h10.5a3.5 3.5 0 0 0 0-7 5.5 5.5 0 0 0-10.7-1.8A4 4 0 0 0 7 18Z\"/>"),
        ["backend"] = new(Stroke, "<path d=\"m8 9-4 3 4 3M16 9l4 3-4 3M13.5 6.5l-3 11\"/>"),
        ["frontend"] = new(Stroke, "<rect x=\"3\" y=\"4\" width=\"18\" height=\"13\" rx=\"1.5\"/><path d=\"M8 21h8M12 17v4\"/>"),
        ["ai"] = new(Stroke, "<path d=\"M12 3v2M12 19v2M3 12h2M19 12h2M5.6 5.6l1.5 1.5M16.9 16.9l1.5 1.5M5.6 18.4l1.5-1.5M16.9 7.1l1.5-1.5\"/><rect x=\"8\" y=\"8\" width=\"8\" height=\"8\" rx=\"2\"/>"),
        ["languages"] = new(Stroke, "<circle cx=\"12\" cy=\"12\" r=\"9\"/><path d=\"M3 12h18M12 3a14 14 0 0 1 0 18 14 14 0 0 1 0-18Z\"/>"),
        ["architecture"] = new(Stroke, "<rect x=\"3\" y=\"3\" width=\"7\" height=\"6\" rx=\"1.5\"/><rect x=\"14\" y=\"3\" width=\"7\" height=\"6\" rx=\"1.5\"/><rect x=\"8.5\" y=\"15\" width=\"7\" height=\"6\" rx=\"1.5\"/><path d=\"M6.5 9v1.5A1.5 1.5 0 0 0 8 12h8a1.5 1.5 0 0 0 1.5-1.5V9M12 12v3\"/>"),
        ["briefcase"] = new(Stroke, "<rect x=\"3\" y=\"7\" width=\"18\" height=\"13\" rx=\"2\"/><path d=\"M8 7V5a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2M3 13h18\"/>"),
        ["graduation"] = new(Stroke, "<path d=\"M2 9.5 12 4.5l10 5-10 5-10-5Z\"/><path d=\"M6 11.5v4.5c0 1.5 2.7 3 6 3s6-1.5 6-3v-4.5M22 9.5v5\"/>"),
        ["sun"] = new(Stroke, "<circle cx=\"12\" cy=\"12\" r=\"4\"/><path d=\"M12 2v2M12 20v2M4.9 4.9l1.4 1.4M17.7 17.7l1.4 1.4M2 12h2M20 12h2M4.9 19.1l1.4-1.4M17.7 6.3l1.4-1.4\"/>"),
        ["moon"] = new(Stroke, "<path d=\"M20 14.5A8 8 0 1 1 9.5 4a6.5 6.5 0 0 0 10.5 10.5Z\"/>"),
        ["sparkles"] = new(Stroke, "<path d=\"m12 3 1.9 5.1L19 10l-5.1 1.9L12 17l-1.9-5.1L5 10l5.1-1.9L12 3ZM19 15l.7 1.8 1.8.7-1.8.7L19 20l-.7-1.8-1.8-.7 1.8-.7L19 15Z\"/>"),
        ["terminal"] = new(Stroke, "<rect x=\"3\" y=\"4\" width=\"18\" height=\"16\" rx=\"2\"/><path d=\"m7 9 3 3-3 3M13 15h4\"/>"),
        ["bot"] = new(Stroke, "<rect x=\"4\" y=\"8\" width=\"16\" height=\"12\" rx=\"3\"/><path d=\"M12 4.5V8M9 13v2M15 13v2\"/><circle cx=\"12\" cy=\"3.5\" r=\"1\"/>"),
        ["server"] = new(Stroke, "<rect x=\"3\" y=\"4\" width=\"18\" height=\"7\" rx=\"2\"/><rect x=\"3\" y=\"13\" width=\"18\" height=\"7\" rx=\"2\"/><path d=\"M7 7.5h.01M7 16.5h.01\"/>"),
        ["lightbulb"] = new(Stroke, "<path d=\"M9 18h6M10 21h4M12 3a6 6 0 0 0-3.5 10.9c.6.5 1 1.2 1 2v.1h5v-.1c0-.8.4-1.5 1-2A6 6 0 0 0 12 3Z\"/>"),
        ["message"] = new(Stroke, "<path d=\"M4 5h16v11H9l-5 4V5Z\"/><path d=\"M8 9.5h8M8 12.5h5\"/>"),
        ["file-code"] = new(Stroke, "<path d=\"M14 3H6a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V9l-6-6Z\"/><path d=\"M14 3v6h6M10 13l-2 2 2 2M14 13l2 2-2 2\"/>"),
        ["external"] = new(Stroke, "<path d=\"M14 4h6v6M20 4l-9 9M18 14v5a1 1 0 0 1-1 1H5a1 1 0 0 1-1-1V7a1 1 0 0 1 1-1h5\"/>"),
        ["x"] = new(Stroke, "<path d=\"M6 6l12 12M18 6 6 18\"/>"),
        ["command"] = new(Stroke, "<path d=\"M9 6a3 3 0 1 0-3 3h12a3 3 0 1 0-3-3v12a3 3 0 1 0 3-3H6a3 3 0 1 0 3 3V6Z\"/>"),
        ["database"] = new(Stroke, "<ellipse cx=\"12\" cy=\"5.5\" rx=\"8\" ry=\"3\"/><path d=\"M4 5.5v13c0 1.7 3.6 3 8 3s8-1.3 8-3v-13M4 12c0 1.7 3.6 3 8 3s8-1.3 8-3\"/>"),
        ["zap"] = new(Stroke, "<path d=\"M13 3 4 14h7l-1 7 9-11h-7l1-7Z\"/>"),
        ["box"] = new(Stroke, "<path d=\"M21 8 12 3 3 8l9 5 9-5ZM3 8v8l9 5 9-5V8M12 13v8\"/>"),
        ["git-branch"] = new(Stroke, "<circle cx=\"6\" cy=\"5\" r=\"2\"/><circle cx=\"6\" cy=\"19\" r=\"2\"/><circle cx=\"18\" cy=\"7\" r=\"2\"/><path d=\"M6 7v10M18 9c0 4.5-6 4-10.5 8.5\"/>"),
        ["shield"] = new(Stroke, "<path d=\"M12 3 20 6v6c0 5-3.5 8-8 9-4.5-1-8-4-8-9V6l8-3Z\"/><path d=\"m9 12 2 2 4-4\"/>"),
        ["result"] = new(Stroke, "<path d=\"M8 4H6a2 2 0 0 0-2 2v4l-2 2 2 2v4a2 2 0 0 0 2 2h2M16 4h2a2 2 0 0 1 2 2v4l2 2-2 2v4a2 2 0 0 1-2 2h-2\"/><path d=\"m9 12 2 2 4-4\"/>"),
        ["gateway"] = new(Stroke, "<circle cx=\"12\" cy=\"12\" r=\"3\"/><path d=\"M3 12h6M15 12h6M12 3v6M12 15v6\"/><circle cx=\"3\" cy=\"12\" r=\"1\"/><circle cx=\"21\" cy=\"12\" r=\"1\"/><circle cx=\"12\" cy=\"3\" r=\"1\"/><circle cx=\"12\" cy=\"21\" r=\"1\"/>"),
        ["mountain"] = new(Stroke, "<path d=\"m3 20 6.5-11 4 6.5 2.5-3.5L21 20H3Z\"/>"),
        ["hash"] = new(Stroke, "<path d=\"M5 9h14M5 15h14M10 3 8 21M16 3l-2 18\"/>"),
        ["star"] = new(Brand, "<path d=\"M8 .25a.75.75 0 0 1 .673.418l1.882 3.815 4.21.612a.75.75 0 0 1 .416 1.279l-3.046 2.97.719 4.192a.75.75 0 0 1-1.088.791L8 12.347l-3.766 1.98a.75.75 0 0 1-1.088-.79l.72-4.194L.818 6.374a.75.75 0 0 1 .416-1.28l4.21-.611L7.327.668A.75.75 0 0 1 8 .25Z\"/>", Filled: true),
        ["github"] = new(Brand, "<path d=\"M8 0C3.58 0 0 3.58 0 8c0 3.54 2.29 6.53 5.47 7.59.4.07.55-.17.55-.38 0-.19-.01-.82-.01-1.49-2.01.37-2.53-.49-2.69-.94-.09-.23-.48-.94-.82-1.13-.28-.15-.68-.52-.01-.53.63-.01 1.08.58 1.23.82.72 1.21 1.87.87 2.33.66.07-.52.28-.87.51-1.07-1.78-.2-3.64-.89-3.64-3.95 0-.87.31-1.59.82-2.15-.08-.2-.36-1.02.08-2.12 0 0 .67-.21 2.2.82.64-.18 1.32-.27 2-.27.68 0 1.36.09 2 .27 1.53-1.04 2.2-.82 2.2-.82.44 1.1.16 1.92.08 2.12.51.56.82 1.27.82 2.15 0 3.07-1.87 3.75-3.65 3.95.29.25.54.73.54 1.48 0 1.07-.01 1.93-.01 2.2 0 .21.15.46.55.38A8.01 8.01 0 0 0 16 8c0-4.42-3.58-8-8-8Z\"/>", Filled: true),
        ["linkedin"] = new(Brand, "<path d=\"M0 1.15C0 .52.53 0 1.19 0h13.62C15.47 0 16 .52 16 1.15v13.7c0 .63-.53 1.15-1.19 1.15H1.19C.53 16 0 15.48 0 14.85V1.15Zm4.94 12.32V6.16H2.42v7.31h2.52ZM3.68 5.13c.88 0 1.43-.58 1.43-1.31-.02-.74-.55-1.31-1.41-1.31-.86 0-1.43.57-1.43 1.31 0 .73.55 1.31 1.39 1.31h.02Zm4.59 8.34v-4.08c0-.22.02-.44.08-.6.18-.44.58-.9 1.26-.9.89 0 1.24.68 1.24 1.68v3.9h2.52V9.24c0-2.33-1.24-3.41-2.9-3.41-1.34 0-1.93.74-2.26 1.26h.02v-1.08H6.72c.03.71 0 7.31 0 7.31h2.55Z\"/>", Filled: true),
    }.ToFrozenDictionary();

    public static IconDef Get(string name) => Map.TryGetValue(name, out var def) ? def : Map["sparkles"];

    /// <summary>Ergänzt pathLength="1" an allen Formen, damit CSS sie per stroke-dashoffset „zeichnen" kann.</summary>
    public static string Drawable(string body) => ShapeTag().Replace(body, "<$1 pathLength=\"1\"");

    [GeneratedRegex("<(path|circle|rect|ellipse|line|polyline)(?= )")]
    private static partial Regex ShapeTag();
}
