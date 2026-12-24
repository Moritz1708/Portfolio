using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace Portfolio.Components.Shared;

/// <summary>
/// Zweifarbiger Text: Mit Sternchen markierte Stellen („*Wissen.* Dokumente …") werden zu
/// &lt;strong&gt;. Die Farben setzt die Klasse <c>two-tone</c> am umgebenden Element.
/// </summary>
public sealed class TwoTone : ComponentBase
{
    [Parameter, EditorRequired] public string Text { get; set; } = "";

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        var parts = Text.Split('*');
        for (var i = 0; i < parts.Length; i++)
        {
            if (i % 2 == 0)
            {
                builder.AddContent(0, parts[i]);
                continue;
            }

            builder.OpenElement(1, "strong");
            builder.AddContent(2, parts[i]);
            builder.CloseElement();
        }
    }
}
