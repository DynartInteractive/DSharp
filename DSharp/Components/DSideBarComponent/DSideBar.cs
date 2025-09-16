using DSharp.Render;
using DSharp.Utils;

namespace DSharp.Components.DSideBarComponent;

[DHtmlTag("ds-sidebar")]
public class DSideBar(DAttributes attributes, string innerHtml, IServiceProvider serviceProvider) : DComponent(attributes, innerHtml, serviceProvider)
{
    public override string ViewPath { get; } = "DSideBarComponent/ds-sidebar";
}