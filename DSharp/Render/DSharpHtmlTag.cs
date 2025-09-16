using DSharp.Utils;

namespace DSharp.Render;

[DHtmlTag("ds")]
public class DSharpHtmlTag(DAttributes attributes, string innerHtml, IServiceProvider serviceProvider) : DHtmlTag(attributes, innerHtml, serviceProvider)
{
    public override string RenderScript()
    {
        if (Attributes.TryGetValue("section", out var section))
        {
            if (innerHtml == "")
            {
                return "{{ ds.RenderSection('" + section + "') }}\n";
            }
            return "{% ds.StartSection('" + section + "') %}\n" + innerHtml + "{% ds.EndSection() %}\n";
        }

        if (Attributes.TryGetValue("require", out var require))
        {
            return "{% ds.Require('" + require + "') %}\n";
        }
        return "";
    }
}