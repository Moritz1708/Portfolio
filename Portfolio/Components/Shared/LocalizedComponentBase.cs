using Microsoft.AspNetCore.Components;
using Portfolio.Data;

namespace Portfolio.Components.Shared;

/// <summary>
/// Basis für alle Komponenten mit übersetzbarem Inhalt: abonniert
/// <see cref="SiteContent.LanguageChanged"/> und rendert beim Sprachwechsel neu.
/// Ersetzt die früher in jeder Komponente wiederholte Event-Boilerplate.
/// </summary>
public abstract class LocalizedComponentBase : ComponentBase, IDisposable
{
    protected LocalizedComponentBase() => SiteContent.LanguageChanged += OnLanguageChanged;

    /// <summary>Aktuelle Sprachversion — Kurzform für <see cref="SiteContent.Current"/>.</summary>
    protected static Content C => SiteContent.Current;

    protected static ChromeCopyContent Chrome => SiteContent.Current.Chrome;

    protected static SectionCopyContent Copy => SiteContent.Current.SectionCopy;

    protected virtual void OnLanguageChanged() => InvokeAsync(StateHasChanged);

    public virtual void Dispose()
    {
        SiteContent.LanguageChanged -= OnLanguageChanged;
        GC.SuppressFinalize(this);
    }
}
