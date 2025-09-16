namespace DSharp.Theme;

public class DTheme
{
    // Meta information
    public string Name { get; set; } = "Default";
    public string Author { get; set; } = "Dynart";
    public string Version { get; set; } = "1.0";
    
    // Icons configuration
    public string IconPattern { get; set; } = "<i class='{0}'></i>";
    public Dictionary<string, List<string>> Icons = new ()
    {
        { "user", new List<string> { "fa-solid fa-user" } },
        { "file", new List<string> { "fa-solid fa-file" } },
        { "folder", new List<string> { "fa-solid fa-folder" } }
    };
}