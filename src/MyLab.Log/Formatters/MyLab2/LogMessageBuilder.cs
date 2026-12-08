using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MyLab.Log.ColorizedConsoleLogger;
using MyLab.Log.Core;
using MyLab.Log.Logging;
using System.Text;

namespace MyLab.Log.Formatters.MyLab2;

class LogMessageBuilder<TState>(LogEntry<TState> entry, MyLabLogOptions options)
{
    const string DefaultTimeStampFormat = "HH:mm:ss.fff";

    readonly LogMessageContentWriter _contentWriter = new LogMessageContentWriter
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
        msgBuilder.Append($"[{GetTimeStamp()}] ");

        //_coloredLogLevelSource.Write(msgBuilder, logEntry.LogLevel);
        msgBuilder.Append($": [{NormalizeCategory(logEntry.Category)}");

        if (logEntry.EventId.Id != 0)
            msgBuilder.Append($":{logEntry.EventId.Id}");
        msgBuilder.Append("] ");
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

    
}