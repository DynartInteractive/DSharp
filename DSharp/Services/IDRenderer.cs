using DSharp.Utils;
using DSharp.Render;

namespace DSharp.Services;

public interface IDRenderer
{
    string Render(string viewPath, object? model = null);
    DHtmlTag Create(string tagName, object? attributes = null, string innerHtml = "");
    public DViewData ViewData { get; }
}