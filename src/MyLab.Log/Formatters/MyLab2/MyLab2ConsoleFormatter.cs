using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging.Console;
using Microsoft.Extensions.Options;
using MyLab.Log.Core;
using MyLab.Log.ExceptionModel;

namespace MyLab.Log.Formatters.MyLab2;

public class MyLab2ConsoleFormatter : ConsoleFormatter
{
    public const string FormatterName = "mylab2";
    const string DefaultTimeStampFormat = "HH:mm:ss.fff";

    readonly MyLabFormatterOptions _options;

    readonly ColoredLogLevelSource _coloredLogLevelSource;

    public MyLab2ConsoleFormatter
        (
            IOptions<ConsoleFormatterOptions> consoleOptions,
            IOptions<SimpleConsoleFormatterOptions> simpleConsoleOptions,
            IOptions<MyLabFormatterOptions> mylabOptions
        ) : base(FormatterName)
    {
        _options = mylabOptions.Value.JoinConsoleFormatterOptions(consoleOptions.Value, simpleConsoleOptions.Value);
        _coloredLogLevelSource = new ColoredLogLevelSource(_options);
    }

    public override void Write<TState>(in LogEntry<TState> logEntry, IExternalScopeProvider? scopeProvider, TextWriter textWriter)
    {
        var msgBuilder = new StringBuilder();

        msgBuilder.Append($"[{GetTimeStamp()}] ");

        _coloredLogLevelSource.Write(msgBuilder, logEntry.LogLevel);
        msgBuilder.Append($": [{logEntry.Category}");

        if (logEntry.EventId.Id != 0)
            msgBuilder.Append($":{logEntry.EventId.Id}");
        msgBuilder.Append("] ");

        WriteEntry(msgBuilder, logEntry);

        var fullMessage = msgBuilder.ToString();

        textWriter.WriteLine(fullMessage);
        _options.DebugWriter?.WriteLine(fullMessage);
    }

    string GetTimeStamp() => GetNow().ToString(_options.TimestampFormat ?? DefaultTimeStampFormat);

    DateTimeOffset GetNow() => _options.UseUtcTimestamp ? DateTimeOffset.UtcNow : DateTimeOffset.Now;

    void WriteEntry<TState>(StringBuilder sb, in LogEntry<TState> logEntry)
    {
        
        if (logEntry.State is LogState mylabLogState)
        {
        }
        else
        {
            var msg = logEntry.Formatter(logEntry.State, null);
            mylabLogState = new LogState
            (
                msg,
                Exception: logEntry.Exception != null ? ExceptionDto.Create(logEntry.Exception) : null
            );
        }

        sb.Append(ToSingleString(mylabLogState.Message));

        if (logEntry.Exception != null && _options.SingleLine is not true)
        {
            sb.AppendLine();
            sb.Append('\t');
            sb.Append(ShiftString(logEntry.Exception.ToString()));
            //sb.Append(logEntry.Exception);
        }
    }

    string ShiftString(string origin) => origin.Replace(Environment.NewLine, Environment.NewLine + "\t");

    string ToSingleString(string origin) => origin.Replace("\n", " ");
}