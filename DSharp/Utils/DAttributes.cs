using System.Text;
using System.Web;

using Newtonsoft.Json;
namespace DSharp.Utils;

public class DAttributes : Dictionary<string, object?>
{
    public const string IdAttribute = "ds-id";
    public const string VarAttribute = "var";
    
    public HashSet<string> Paths { get; } = new();
    public HashSet<string> Flags { get; } = new();

    public DAttributes(object? attributes = null)
    {
        if (attributes == null)
        {
            return;
        }
        foreach (var property in attributes.GetType().GetProperties())
        {
            var value = property.GetValue(attributes);
            this[DStringUtil.ConvertCamelCaseToDashSeparated(property.Name)] = value;
        }
    }
    
    public int GetInt(string name, int defaultValue = 0)
    {
        TryGetValue(name, out var value);
        return int.TryParse(value?.ToString(), out var intValue) ? intValue : defaultValue;
    }
    
    public float GetFloat(string name, float defaultValue = 0)
    {
        TryGetValue(name, out var value);
        return float.TryParse(value?.ToString(), out var floatValue) ? floatValue : defaultValue;
    }
    
    public double GetDouble(string name, double defaultValue = 0)
    {
        TryGetValue(name, out var value);
        return double.TryParse(value?.ToString(), out var doubleValue) ? doubleValue : defaultValue;
    }

    public bool GetBool(string name, bool defaultValue = false)
    {
        TryGetValue(name, out var value);
        return bool.TryParse(value?.ToString(), out var boolValue) ? boolValue : defaultValue;
    }    
    
    public DateTime GetDateTime(string name, DateTime defaultValue = new())
    {
        if (!TryGetValue(name, out var value))
        {
            return defaultValue;
        }
        if (value is DateTime)
        {
            return (DateTime)value;
        }
        return DStringUtil.DateTimeFromString(value.ToString(), defaultValue);
    }
    
    public string GetString(string name, string defaultValue = "")
    {
        return TryGetValue(name, out var value) ? value.ToString() : defaultValue;
    }

    public bool IsPath(string name)
    {
        return Paths.Contains(name);
    }

    public bool IsFlag(string name)
    {
        return Flags.Contains(name);
    }
    
    public override string ToString()
    {
        var sb = new StringBuilder();
        foreach (var attribute in Keys)
        {
            if (attribute is IdAttribute or VarAttribute)
            {
                continue;
            }
            if (IsFlag(attribute))
            {
                if (GetBool(attribute))
                {
                    sb.Append($" {attribute}");                    
                }
            }
            else
            {
                var value = this[attribute];
                if (value is DateTime dateTime)
                {
                    value = DStringUtil.DateTimeToString(dateTime);
                } else if (value is bool boolValue)
                {
                    value = boolValue ? "true" : "false";
                }
                
                var encodedValue = HttpUtility.HtmlEncode(value);
                sb.Append($" {attribute}=\"{encodedValue}\"");                
            }
        }
        return sb.ToString();
    }

    
    public IEnumerable<string> GetPaths()
    {
        return Keys.Where(IsPath);
    }

    public string ToScriptString()
    {
        return JsonConvert.SerializeObject(this);
    }
}