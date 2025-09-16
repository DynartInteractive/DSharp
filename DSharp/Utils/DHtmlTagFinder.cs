using System.Reflection;

namespace DSharp.Utils;

using Render;

public static class DHtmlTagFinder
{
    private static readonly Dictionary<string, Type> Classes = new();
    private static readonly Dictionary<string, bool> SingleTag = new();
    
    public static Dictionary<string, Type> GetClasses()
    {
        return Classes.Count > 0 ? Classes : FindClasses();
    }

    private static Dictionary<string, Type> FindClasses()
    {
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            foreach (var type in assembly.GetTypes())
            {
                if (!type.IsClass)
                {
                    continue;
                }
                var attribute = type.GetCustomAttribute<DHtmlTagAttribute>(inherit: false);
                if (attribute == null)
                {
                    continue;
                }
                Classes[attribute.TagName] = type;
                SingleTag[attribute.TagName] = attribute.SingleTag;
            }
        }
        return Classes;
    }

    public static bool IsSingleTag(string tagName)
    {
        return SingleTag.ContainsKey(tagName) && SingleTag[tagName];
    }

}