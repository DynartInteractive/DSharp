using DSharp.Theme;

namespace DSharp.Components.DMenuComponent;

using Utils;
using Render;

[DHtmlTag("ds-menu")]
public class DMenu(DAttributes attributes, string innerHtml, IServiceProvider serviceProvider) : DComponent(attributes, innerHtml, serviceProvider)
{
    public DWeightedList<DAction> Actions { get; } = new();
    public DWeightedList<DMenu> SubMenus { get; } = new();
    public string Label { get; set;  } = "";
    public DIcon? Icon { get; set;  } = null;
    public override string ViewPath { get; } = ":/Components/DMenuComponent/ds-menu";
}