using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using MyLab.Log.ColorizedConsoleLogger;
using MyLab.Log.Core;
using MyLab.Log.Logging;
using Spectre.Console;
using System.Text;

namespace MyLab.Log.Formatters.MyLab2;

class LogMessageBuilder<TState>(LogEntry<TState> entry, MyLabLogOptions options, Colorizing colorizing)
{
    const string DefaultTimeStampFormat = "HH:mm:ss.fff";

    readonly LogMessageContentWriter _contentWriter = new (colorizing)
    {
        OmitDetails = options.OmitDetails
    };

    public string Build(LogLevel minimumLevel, IExternalScopeProvider? scopeProvider, out LogState resultLogState)
    {
        var msgBuilder = new StringBuilder();

        WriteHeader(entry, msgBuilder);

        resultLogState = LogEntryStateFactory.Create(entry, scopeProvider, minimumLevel);

        _contentWriter.WriteContent(resultLogState, msgBuilder);

        return msgBuilder.ToString();
    }

    void WriteHeader(LogEntry<TState> logEntry, StringBuilder msgBuilder)
    {
        msgBuilder.Append(colorizing.Colorize($"[{GetTimeStamp()}] ", Colorizing.HeaderColor));
        msgBuilder.Append(LevelMarkup(logEntry.LogLevel));
        msgBuilder.Append(colorizing.Colorize($": [{NormalizeCategory(logEntry.Category)}", Colorizing.HeaderColor));

        if (logEntry.EventId.Id != 0)
            msgBuilder.Append(colorizing.Colorize($":{logEntry.EventId.Id}", Colorizing.HeaderColor));
        msgBuilder.Append(colorizing.Colorize("] ", Colorizing.HeaderColor));
    }

    string GetTimeStamp() => GetNow().ToString(options.TimestampFormat ?? DefaultTimeStampFormat);

    DateTimeOffset GetNow() => options.UseUtcTimestamp ? DateTimeOffset.UtcNow : DateTimeOffset.Now;

    string NormalizeCategory(string category)
    {
        var lastSeparatorPos = category.LastIndexOf('.');
        return lastSeparatorPos != -1
            ? category.Substring(lastSeparatorPos + 1)
            : category;
    }

    string LevelMarkup(LogLevel logLevel) => logLevel switch
    {
        LogLevel.Trace => colorizing.Colorize("trce", Colorizing.TraceLevelMarkupColor),
        LogLevel.Debug => colorizing.Colorize("dbug", Colorizing.DebugLevelMarkupColor),
        LogLevel.Information => colorizing.Colorize("info", Colorizing.InformationLevelMarkupColor),
        LogLevel.Warning => colorizing.Colorize("warn", Colorizing.WarningLevelMarkupColor),
        LogLevel.Error => colorizing.Colorize("fail", Colorizing.ErrorLevelMarkupColor),
        LogLevel.Critical => colorizing.Colorize("crit", Colorizing.CriticalLevelMarkupColor),
        _ => throw new IndexOutOfRangeException("Log level out of range")
    };
}