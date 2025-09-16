namespace DSharp.Render;

[AttributeUsage(AttributeTargets.Class)]
public class DHtmlTagAttribute(string tagName, string outputTagName = "", bool singleTag = true) : Attribute
{
    public string TagName { get; } = tagName;
    public string OutputTagName { get; } = outputTagName;
    public bool SingleTag { get; } = singleTag;
}