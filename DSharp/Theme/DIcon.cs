using DSharp.Utils;
using DSharp.Render;

namespace DSharp.Theme;

[DHtmlTag("ds-icon", "")]
public class DIcon(DAttributes attributes, string innerHtml, IServiceProvider serviceProvider) : DHtmlTag(attributes, innerHtml, serviceProvider)
{
    public string Name { get; set; } = attributes.GetString("name");

    public override string RenderHtml()
    {
        return "<i class=\"" + Name + "\"></i>"; // TODO: use dtheme.json
    }
}