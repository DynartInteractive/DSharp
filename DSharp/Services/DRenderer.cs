using System.Text;
using System.Text.RegularExpressions;
using Microsoft.ClearScript;
using Microsoft.ClearScript.V8;
using Microsoft.Extensions.Logging;

using HtmlAgilityPack;

using DSharp.Utils;
using DSharp.Render;
using DSharp.Theme;
using Microsoft.Extensions.Configuration;

namespace DSharp.Services;

public class DRenderer(ILogger<DRenderer> logger, IServiceProvider serviceProvider, IConfiguration configuration)
    : IDRenderer
{
    private DRendererState State { get; } = new();
    
    public DViewData ViewData { get; } = new();
    public DTheme Theme { get; } = new();

    public DHtmlTag Create(string tagName, object? attributes = null, string innerHtml = "")
    {
        return Create(tagName, new DAttributes(attributes), innerHtml);
    }
    
    public DHtmlTag Create(string tagName, DAttributes attributes, string innerHtml = "") // do not make it private!
    {
        // Get the class for the given `tagName`
        var tagTypeByName = DHtmlTagFinder.GetClasses();
        if (!tagTypeByName.TryGetValue(tagName, out var tagType))
        {
            throw new ArgumentException($"DHtmlTag not found with tag name `<{tagName}>`");
        }
        
        // Create a unique ID and assign it
        string id = Guid.NewGuid().ToString();
        attributes[DAttributes.IdAttribute] = id;
        
        // Create the `DHtmlTag`
        var result = Activator.CreateInstance(tagType, attributes, innerHtml, serviceProvider);
        if (result == null)
        {
            throw new ArgumentException($"Couldn't create `<{tagName}>`");
        }
        
        // Store the created `DHtmlTag` by the unique ID and return with it
        var tagResult = (DHtmlTag)result;
        State.TagsById[id] = tagResult;            
        return tagResult;
    }

    private static DAttributes CreateAttributesByHtmlNode(HtmlNode node)
    {
        var attributes = new DAttributes();
        foreach (var attribute in node.Attributes)
        {
            attributes[attribute.Name] = attribute.Value;
        }
        return attributes;
    }

    private DHtmlTag Create(HtmlNode node)
    {
        return Create(node.Name, CreateAttributesByHtmlNode(node), node.InnerHtml);
    }

    public DHtmlTag? GetById(string id) // do not make it private!
    {
        return State.TagsById.TryGetValue(id, out var value) ? value : null;
    }

    private string GetFilePath(string viewPath)
    {
        var dsConfig = configuration.GetSection("DSharp");
        var basePath = dsConfig["BasePath"];
        
        // TODO: use DTheme to decide which file path should be returned
        var path = viewPath + ".dshtml";
        return path.Replace(":/", basePath);
    }
    
    public string Render(string viewPath, object? model)
    {
        logger.Log(LogLevel.Debug, $"Render {viewPath}");
        
        var parentTag = model as DHtmlTag; // null if not a DHtmlTag
        RenderDsHtml(viewPath, true, parentTag);
        
        // Gather the pieces
        var dshtmlBuilder = new StringBuilder();
        foreach (var entry in State.Templates)
        {
            dshtmlBuilder.Append($"{entry.Value}");
        }
        var dshtml = dshtmlBuilder.ToString();
        logger.Log(LogLevel.Debug, $"-- .dshtml output:\n{dshtml}");

        // Convert to JavaScript and run it
        var script = DHtmlConverter.ConvertToScript(dshtml);
        logger.Log(LogLevel.Debug, $"-- JavaScript output:\n{script}");
        using (var engine = new V8ScriptEngine())
        {
            engine.AddHostObject("ds", this);
            engine.AddHostObject("viewData", ViewData);
            engine.AddHostObject("model", model);
            engine.Execute(script);
        }

        // Get the HTML output
        var html = State.HtmlBuilders["main"].ToString();
        logger.Log(LogLevel.Debug, $"-- HTML output:\n{html}");
        
        // TODO: postProcess
        
        return html;
    }

    private void RenderDsHtml(string viewPath, bool main, DHtmlTag? parentTag)
    {
        var filePath = GetFilePath(viewPath);
        logger.Log(LogLevel.Debug, $"Render .dshtml, path: {filePath}");
        
        var doc = new HtmlDocument();
        doc.Load(filePath);

        var tagTypeByName = DHtmlTagFinder.GetClasses();
        
        Dictionary<HtmlNode, DHtmlTag?> nodesForReplace = new ();
        foreach (var node in doc.DocumentNode.Descendants())
        {
            // Prepare printed attribute values for escape -> {{{ }}}
            foreach (var attribute in node.Attributes)
            {
                var value = attribute.Value;
                if (!value.StartsWith("{{") || !value.EndsWith("}}"))
                {
                    continue;
                }
                attribute.Value = '{' + value + '}';
            }

            //  If it's a `DHtmlTag`, create and assign the `node` for it
            if (tagTypeByName.ContainsKey(node.Name))
            {
                var tag = Create(node);
                nodesForReplace[node] = tag;
            }
        }
        
        // Loop on the `HtmlNode`s
        foreach (var node in nodesForReplace.Keys)
        {
            // Replace the `node` with the result of the `tag.RenderScript()`
            var tag = nodesForReplace[node];
            if (tag != null)
            {
                var newNode = HtmlNode.CreateNode(tag.RenderScript());
                node.ParentNode.ReplaceChild(newNode, node);
            }
            
            // If the `tag` is not a DComponent or the .dshtml was rendered before, skip it!
            if (tag is not DComponent component || State.Templates.ContainsKey(component.TagName))
            {
                continue;
            }
            
            // Avoid stackoverflow, set a value for the .dshtml that will be rendered
            State.Templates[component.TagName] = ""; 
            
            // Render the .dshtml for the component
            RenderDsHtml(component.ViewPath, false, component);
        }
        
        SaveTemplate(main, parentTag, doc);
    }

    private void SaveTemplate(bool main, DHtmlTag? parentTag, HtmlDocument doc)
    {
        // Save the modified document to a `string output`
        var stream = new MemoryStream();
        doc.Save(stream);
        var output = Encoding.UTF8.GetString(stream.GetBuffer(), 0, (int)stream.Length);
        
        if (parentTag != null)
        {
            // Replace the main `<ds>` and `</ds>`
            output = ReplaceMainDsTag(
                output, 
                "{{ ds.RenderTag(component) }}", 
                "{{ ds.RenderEndTag(component) }}"
            );
        }
        else
        {
            // Remove the main `<ds>` and `</ds>`
            output = ReplaceMainDsTag(output, "", "");
        }

        // Wrap the result into a JavaScript function
        var tagName = parentTag != null ? parentTag.TagName : "main";
        var tagFunctionName = DStringUtil.GetTagFunctionName(tagName);
        var jsOutput = "{% function " + tagFunctionName + "(component) { %}\n";
        jsOutput += output + "\n";
        jsOutput += "{% } %}\n";

        // If this is the main template, call the function
        if (main)
        {
            jsOutput += "{% " + tagFunctionName + "(model) %}\n";
        }

        // Save the result
        State.Templates[tagName] = jsOutput;
    }
        
    public static string ReplaceMainDsTag(string xml, string open, string close)
    {
        // Regular expression to match the opening and closing <ds> tags
        var newLineStr = open == "" ? @"\n" : "";
        var pattern = $@"^\s*<ds>{newLineStr}(.*){newLineStr}</ds>\s*$";
        
        // Replace the found pattern with the inner group which replaces the <ds> tags
        return open + Regex.Replace(xml, pattern, $"$1", RegexOptions.Singleline) + close;
    }

    public string RenderTag(string tagName, DAttributes attributes)
    {
        // If it has a unique ID
        if (attributes.ContainsKey(DAttributes.IdAttribute))
        {
            // Get the DHtmlTag
            var id = attributes.GetString(DAttributes.IdAttribute);
            var tag = GetById(id);
            if (tag != null) {
                // If it has RenderHtml output, return with that
                var html = tag.RenderHtml();
                if (html != "")
                {
                    return html;
                }            
            }
        }
        // ... otherwise just render the HTML tag
        var endStr = DHtmlTagFinder.IsSingleTag(tagName) ? " />" : ">";
        return $"<{tagName}{attributes}" + endStr;
    }
    
    // The following functions called from JavaScript
    
    public string RenderTag(string tagName, ScriptObject scriptObject)
    {
        var attributes = new DAttributes();
        foreach (var name in scriptObject.PropertyNames)
        {
            attributes[name] = scriptObject[name];
        }
        return RenderTag(tagName, attributes);
    }
    
    public string RenderTag(DHtmlTag tag) 
    {
        return RenderTag(tag.TagName, tag.Attributes);
    }
    
    
    public string RenderEndTag(DHtmlTag tag)
    {
        return $"</{tag.TagName}>";
    }    
    
    public string RenderEndTag(string tagName)
    {
        return $"</{tagName}>";
    }

    public string EscapeText(string text)
    { 
        return text; // TODO
    }

    public string EscapeValue(string value)
    {
        return value; // TODO
    }
    
    public void Print(string text)
    {
        State.HtmlBuilders[State.SectionStack.Peek()].Append(text);
    }
    
    public void PrintSafe(string text)
    {
        State.HtmlBuilders[State.SectionStack.Peek()].Append(EscapeText(text));
    }
    
    public void PrintSafeValue(string text)
    {
        State.HtmlBuilders[State.SectionStack.Peek()].Append(EscapeValue(text));
    }

    public void StartSection(string name)
    {
        if (!State.HtmlBuilders.ContainsKey(name))
        {
            State.HtmlBuilders[name] = new StringBuilder();
        }
        State.SectionStack.Push(name);
    }

    public void EndSection()
    {
        State.SectionStack.Pop();
    }

    public string RenderSection(string name)
    {
        return State.HtmlBuilders[name].ToString();
    }

    public void Require(string name)
    {
        // TODO
    }
}