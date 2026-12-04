using System.Text;
using MyLab.Log.Core;
using MyLab.Log.Serializing.SeparatedString;
using MyLab.Log.Serializing.Yaml;

namespace MyLab.Log.Formatters.MyLab2;

class LogStateStringWriter
{
    private const int MaxShortFactsLenght = 200;

    public bool MessageOnly { get; set; }

    public string Shift { get; set; } = "  ";

    public void Write(LogState logState, StringBuilder sb)
    {
        PrepareLogParts(logState, out var message, out var props);

        sb.Append(message);

        if (MessageOnly || props == null) return;

        sb.AppendLine();
        var propsYaml = YamlLogStatePropertiesSerializer.Serialize(props);
        sb.Append(Shift + ShiftString(propsYaml.TrimEnd()));
    }

    private void PrepareLogParts(LogState logState, out string message, out LogStateProperties? props)
    {
        if (logState.Properties?.Facts != null && TryShortFacts(logState.Properties.Facts, out var shortenFacts))
        {
            message = ToSingleString($"{logState.Message} [{shortenFacts}]");
            props = new LogStateProperties
            {
                Exception = logState.Properties.Exception
            };
        }
        else
        {
            message = ToSingleString(logState.Message);
            props = logState.Properties;
        }
    }

    static bool TryShortFacts(LogFacts facts, out string? shortenFacts)
    {
        var factValues = facts
            .Select(f => f.Value.Value)
            .ToArray();

        shortenFacts = null;

        if
        (
            factValues.Length == 0 ||
            factValues.Any(v => !SeparatedStringFactsSrializer.IsSupportedType(v?.GetType()))
        ) return false; 
        
        shortenFacts = SeparatedStringFactsSrializer.Serialize(facts);

        if (shortenFacts.Length > MaxShortFactsLenght)
        {
            shortenFacts = null;
            return false;
        }

        return true;
    }

    string ShiftString(string origin) => origin.Replace(Environment.NewLine, Environment.NewLine + Shift);

    string ToSingleString(string origin) => origin.Replace("\n", " ");
}