using System.Text.RegularExpressions;

namespace Portfolio.Components.Shared;

/// <summary>
/// Setzt unsichtbare Umbruchstellen (U+200B) an CamelCase-Grenzen, damit lange Namen wie
/// „EmployeeManagementSystem" in großen Überschriften sauber umbrechen statt mitten im Wort.
/// </summary>
public static partial class TextBreaks
{
    public static string CamelCase(string text) => CamelBoundary().Replace(text, "\u200B");

    [GeneratedRegex("(?<=[a-z])(?=[A-Z])")]
    private static partial Regex CamelBoundary();
}
