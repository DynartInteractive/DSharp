using DSharp.Utils;

namespace DSharp.Render;

public abstract class DComponent(
    DAttributes attributes, string innerHtml, IServiceProvider serviceProvider
) : DHtmlTag(attributes, innerHtml, serviceProvider)
{
    public virtual string ViewPath { get; } = "";
    
    public override string RenderScript()
    {
        var tagFunctionName = DStringUtil.GetTagFunctionName(TagName);
        var variable = Attributes.GetString(DAttributes.VarAttribute);
        if (variable != "")
        {
            return "{% " + tagFunctionName + "(" + variable + ") %}";
        }

        var id = Attributes.GetString(DAttributes.IdAttribute);
        if (id != "")
        {
            return "{% " + tagFunctionName + "(ds.GetById('" + id + "')) %}";            
        }

        throw new ArgumentException($"No `var` nor `id` was given for `{TagName}`");
    }
}