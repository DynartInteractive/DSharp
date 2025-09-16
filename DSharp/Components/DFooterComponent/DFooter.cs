using DSharp.Render;
using DSharp.Utils;

namespace DSharp.Components.DFooterComponent;

[DHtmlTag("ds-footer")]
public class DFooter(DAttributes attributes, string innerHtml, IServiceProvider serviceProvider) : DComponent(attributes, innerHtml, serviceProvider)
{
    public override string ViewPath { get; } = ":/Components/DFooterComponent/ds-footer";
}