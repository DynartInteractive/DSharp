using DSharp.Render;
using DSharp.Utils;

namespace DSharp.Components.DScriptsComponent;

[DHtmlTag("ds-script", "script", false)]
public class DScript : DHtmlTag
{
    public DScript(
        DAttributes attributes, string innerHtml, IServiceProvider serviceProvider
    ) : base(attributes, innerHtml, serviceProvider)
    {
        attributes.Paths.Add("src");
    }
}