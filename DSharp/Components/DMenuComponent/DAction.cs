using DSharp.Theme;

namespace DSharp.Components.DMenuComponent;

public class DAction
{
    public string Name { get; set; } = "";
    public string Label { get; set; } = "";
    public string Href { get; set; } = "";
    public DIcon? Icon { get; set; } = null;
}