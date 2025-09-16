using DSharp.Utils;
using DSharp.Components.DScriptsComponent;
using DSharp.Components.DStylesComponent;

namespace DSharp.Render;

public class DViewData : Dictionary<string, object>
{
    public DWeightedList<DStyle> Styles { get; } = new();
    public DWeightedList<DScript> Scripts { get; } = new();
    
    public Dictionary<string, string> Meta { get; } = new() {
        { "viewport", "width=device-width, initial-scale=1" }
    };

    public string Title { get; set; } = "";
    public string CharacterSet { get; set; } = "UTF-8";
    public string AutoTranslate { get; set; } = "yes";
    public string Culture { get; set; } = "en";
}