using System.Text;

namespace DSharp.Render;

public class DRendererState
{
    public Dictionary<string, DHtmlTag> TagsById { get; } = new();
    public Dictionary<string, StringBuilder> HtmlBuilders { get; } = new();
    public Dictionary<string, string> Templates { get; } = new();
    public List<DHtmlTag> PostRenderTags { get; } = new();
    public Stack<string> SectionStack { get; } = new();

    public DRendererState()
    {
        SectionStack.Push("main");
    }
}