using DSharp.Utils;

namespace DSharp.Render;

public abstract class DHtmlTag
{
    public virtual bool PostProcess { get; } = false;
    
    public string TagName { get; } = "";
    public string OutputTagName { get; } = "";
    public bool SingleTag { get; } = true;

    public DAttributes Attributes { get; } = new();

    private IServiceProvider ServiceProvider { get; }

    public DHtmlTag(DAttributes attributes, string innerHtml, IServiceProvider serviceProvider)
    {
        // Set service provider
        ServiceProvider = serviceProvider;
        
        // Copy the attributes
        foreach (var entry in attributes)
        {
            Attributes[entry.Key] = entry.Value;
        }

        // Fill up the properties by the DHtmlTagAttribute
        var currentType = GetType();
        if (currentType.GetCustomAttributes(typeof(DHtmlTagAttribute), true)
            .FirstOrDefault() is not DHtmlTagAttribute attribute)
        {
            return;
        }
        TagName = attribute.TagName;
        SingleTag = attribute.SingleTag;
        OutputTagName = attribute.OutputTagName;
    }

    protected T GetService<T>()
    {
        var type = typeof(T);
        var result = ServiceProvider.GetService(type);
        if (result == null)
        {
            throw new NullReferenceException($"Can't get service: {type.Name}");
        }
        return (T)result;
    }

    public virtual string RenderScript()
    {
        var variable = Attributes.GetString(DAttributes.VarAttribute);
        if (variable != "")
        {
            return "{{ ds.RenderTag(" + variable + ") }}"; // TODO: safe variable name
        }

        var id = Attributes.GetString(DAttributes.IdAttribute);
        if (id != "")
        {
            return "{{ ds.RenderTag(ds.GetById('" + id + "')) }}"; // TODO: safe ID
        }
        
        return "{{ ds.RenderTag('" + TagName + "', " + Attributes.ToScriptString() + ") }}";
    }

    public virtual string RenderHtml()
    {
        return "";
    }
}