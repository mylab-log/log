using System.Text;
using MyLab.Log.Core;
using MyLab.Log.Serializing.SeparatedString;
using MyLab.Log.Serializing.Yaml;

namespace MyLab.Log.Formatters.MyLab2;

class LogStateStringWriter
{
    private const int MaxShortFactsLength = 200;

    public bool MessageOnly { get; set; }

    public string Shift { get; set; } = "  ";

    public void Write(LogState logState, StringBuilder sb)
    {
        PrepareLogParts(logState, out var message, out var props);

        sb.Append(message);

        if (MessageOnly || props == null || props.IsEmpty()) return;

        sb.AppendLine();
        var propsYaml = YamlSerializer.Serialize(props.ToFactCollection());
        sb.Append(Shift + ShiftString(propsYaml.TrimEnd()));
    }

    private void PrepareLogParts(LogState logState, out string message, out LogStateProperties? props)
    {
        if (TryShortFacts(logState.Properties.Facts, out var shortenFacts))
        {
            message = ToSingleString($"{ColoredLogLevelSource.GetFgColorEscapeCode(ConsoleColor.White)}{logState.Message}{ColoredLogLevelSource.ForegroundEnd} [{shortenFacts}]");
            props = new LogStateProperties
            {
                Exception = logState.Properties.Exception
            };
        }
        else
        {
            message = ToSingleString($"{ColoredLogLevelSource.GetFgColorEscapeCode(ConsoleColor.White)}{logState.Message}{ColoredLogLevelSource.ForegroundEnd}");
            props = logState.Properties;
        }
    }

    static bool TryShortFacts(LogFactCollection facts, out string? shortenFacts)
    {
        var factValues = facts
            .Select(f => f.Value)
            .ToArray();

        shortenFacts = null;

        if
        (
            factValues.Length == 0 ||
            factValues.Any(v => !SeparatedStringFactsSrializer.IsSupportedType(v?.GetType()))
        ) return false; 
        
        shortenFacts = SeparatedStringFactsSrializer.Serialize(facts);

        if (shortenFacts.Length > MaxShortFactsLength)
        {
            shortenFacts = null;
            return false;
        }

        return true;
    }

    string ShiftString(string origin) => origin.Replace(Environment.NewLine, Environment.NewLine + Shift);

    string ToSingleString(string origin) => origin.Replace("\n", " ");
}