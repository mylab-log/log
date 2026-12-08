using System.Text;
using MyLab.Log.Core;
using MyLab.Log.Serializing.Yaml;

namespace MyLab.Log.Formatters.MyLab2;

class LogMessageContentWriter
{
    public string Shift { get; set; } = "  ";
    public bool OmitDetails { get; set; } = false;

    public void WriteContent(LogState logState, StringBuilder sb)
    {
        PrepareLogParts(logState, out var message, out var props);

        sb.Append(message);

        if (OmitDetails || props == null || props.IsEmpty()) return;

        sb.AppendLine();
        var propsYaml = YamlSerializer.Serialize(props.ToFactCollection());
        sb.Append(Shift + ShiftString(propsYaml.TrimEnd()));
    }

    void PrepareLogParts(LogState logState, out string message, out LogStateProperties? props)
    {
        if (ShortFactText.TryFormat(logState.Properties.Facts, out var shortenFacts))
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

    string ShiftString(string origin) => origin.Replace(Environment.NewLine, Environment.NewLine + Shift);

    string ToSingleString(string origin) => origin.Replace("\n", " ");
}