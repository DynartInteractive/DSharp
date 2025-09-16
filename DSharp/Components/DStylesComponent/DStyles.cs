using DSharp.Render;
using DSharp.Utils;

namespace DSharp.Components.DStylesComponent;

[DHtmlTag("ds-styles")]
public class DStyles(DAttributes attributes, string innerHtml, IServiceProvider serviceProvider)
    : DComponent(attributes, innerHtml, serviceProvider)
{
    public override string ViewPath { get; } = ":/Components/DStylesComponent/ds-styles";
    public override bool PostProcess { get; } = true;
}