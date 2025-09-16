using DSharp.Render;
using DSharp.Utils;

namespace DSharp.Components.DScriptsComponent;

[DHtmlTag("ds-scripts")]
public class DScripts(DAttributes attributes, string innerHtml, IServiceProvider serviceProvider)
    : DComponent(attributes, innerHtml, serviceProvider)
{
    public override string ViewPath { get; } = ":/Components/DScriptsComponent/ds-scripts";
    public override bool PostProcess { get; } = true;
}