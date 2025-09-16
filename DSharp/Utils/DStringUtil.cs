using System.Globalization;
using System.Text.RegularExpressions;

namespace DSharp.Utils;

public static class DStringUtil
{
    public const string UtcDateFormat = "yyyy-MM-dd'T'HH:mm:ss.fff'Z'";
        
    public static string DateTimeToString(DateTime value)
    {
        return value.ToString(UtcDateFormat);
    }

    public static DateTime DateTimeFromString(string value, DateTime defaultValue = new())
    {
        return DateTime.TryParseExact(
            value,
            UtcDateFormat,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
            out var dateTimeValue)
            ? dateTimeValue
            : defaultValue;
    }
    
    public static string ConvertCamelCaseToDashSeparated(string input)
    {
        var dashedString = Regex.Replace(input, "(\\B[A-Z])", "-$1");
        dashedString = dashedString.ToLower();
        return dashedString;
    }
    
    
    public static string GetTagFunctionName(string tagName)
    {
        // First, replace any character that is not a letter, digit, or underscore with an underscore
        var safeName = Regex.Replace(tagName, "[^a-zA-Z0-9_]", "_");

        // Check if the first character is not a letter or an underscore. If so, prepend an underscore.
        if (!Regex.IsMatch(safeName, "^[a-zA-Z_]"))
        {
            safeName = "_" + safeName;
        }
        return safeName;
    }

}