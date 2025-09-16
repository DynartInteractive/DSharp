using DSharp.Utils;
using DSharp.Render;

using DSharp.Components.DMenuComponent;

namespace DSharp.Components.DNavBarComponent;

[DHtmlTag("ds-navbar", "nav")]
public class DNavBar(DAttributes attributes, string innerHtml, IServiceProvider serviceProvider) : DComponent(attributes, innerHtml, serviceProvider)
{
    public DWeightedList<DMenu> Menus { get; } = new();
    public override string ViewPath { get; } = ":/Components/DNavBarComponent/ds-navbar";
}