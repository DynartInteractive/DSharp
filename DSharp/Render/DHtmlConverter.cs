using System.Text;

namespace DSharp.Render;

public static class DHtmlConverter
{
    private enum BlockType
    {
        PrintText,    // text block
        Code,         // {% %} block
        PrintSafeText // {{ }} block
    }

    private class State
    {
        public BlockType BlockType { get; set; } = BlockType.PrintText;
        public StringBuilder Text { get; } = new();   // the input for the current block
        public bool SkipNext { get; set; }            // skip the next character in the input?        
        public StringBuilder Script { get; } = new(); // the output script
    }

    public static string ConvertToScript(string template)
    {
        var state = new State();
        for (var i = 0; i < template.Length - 1; i++)
        {
            if (state.SkipNext)
            {
                state.Text.Clear();
                state.SkipNext = false;
            }
            else if (template[i..].StartsWith("{%"))
            {
                AppendText(state, BlockType.Code);
                state.SkipNext = true;
            }
            else if (template[i..].StartsWith("%}"))
            {
                AppendText(state, BlockType.PrintText);
                state.SkipNext = true;
            }
            else if (template[i..].StartsWith("{{"))
            {
                AppendText(state, BlockType.PrintSafeText);
                state.SkipNext = true;
            }
            else if (template[i..].StartsWith("}}"))
            {
                AppendText(state, BlockType.PrintText, template[i..].StartsWith("}}\n"));
                state.SkipNext = true;
            }
            else
            {
                state.Text.Append(template[i]);                
            }
        }
        if (!state.SkipNext)
        {
            state.Text.Append(template[^1]);
        }
        AppendText(state, state.BlockType);
        return state.Script.ToString();
    }

    private static void AppendText(State state, BlockType nextBlockType, bool appendNewLine = false)
    {
        var text = state.Text.ToString();
        
        var newLineAtTheEnd = text.EndsWith('\n');
        var lines = text.Split('\n');
        
        switch (state.BlockType)
        {
            case BlockType.PrintText:
                var length = lines.Length;                
                for (var i = 0; i < length; i++)
                {
                    var lastLine = i == length - 1;
                    if (lastLine && String.IsNullOrWhiteSpace(lines[i]) && nextBlockType == BlockType.Code)
                    {
                        continue;
                    }
                    var endLineStr = lastLine && !newLineAtTheEnd ? "" : "\\n";
                    var safePrintParam = lines[i].Replace("'", "\\'");
                    if (safePrintParam.Length > 0)
                    {
                        state.Script.Append($"ds.Print('{safePrintParam}{endLineStr}')\n");
                    }
                }
                break;
            
            case BlockType.Code:
                foreach (var line in lines)
                {
                    state.Script.Append(line).Append('\n');
                }
                break;
            
            case BlockType.PrintSafeText:
                foreach (var line in lines)
                {
                    string printFunc;
                    string printParam;
                    
                    // Attribute
                    if (line.StartsWith('{') && line.EndsWith('}'))
                    {
                        printFunc = "ds.PrintSafeValue";
                        printParam = line.Substring(1, line.Length - 2);
                    }
                    // Text
                    else
                    {
                        printFunc = "ds.PrintSafe";
                        printParam = line;
                    }

                    var newLineStr = appendNewLine ? " + '\\n'" : "";
                    state.Script.Append($"{printFunc}({printParam}{newLineStr})\n");                        
                }
                break;
        }
        state.BlockType = nextBlockType;
    }
}