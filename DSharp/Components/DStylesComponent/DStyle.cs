using DSharp.Render;
using DSharp.Utils;

namespace DSharp.Components.DStylesComponent;

[DHtmlTag("ds-style", "link")]
public class DStyle : DHtmlTag
{
    public DStyle(
        DAttributes attributes, string innerHtml, IServiceProvider serviceProvider
    ) : base(attributes, innerHtml, serviceProvider)
    {
        attributes.Paths.Add("href");
    }
}