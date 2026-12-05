using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging.Console;
using Microsoft.Extensions.Options;
using MyLab.Log.Core;
using MyLab.Log.ExceptionModel;
using MyLab.Log.Logging;
using System.Text;
using MyLab.Log.Scopes;

namespace MyLab.Log.Formatters.MyLab2;

public class MyLab2ConsoleFormatter : ConsoleFormatter
{
    public const string FormatterName = "mylab2";
    const string DefaultTimeStampFormat = "HH:mm:ss.fff";

    private static readonly IScopeEnricher[] ScopeEnrichers = new[]
    {
        new FactScopeEnricher()
    };

    readonly MyLabFormatterOptions _options;

    readonly ColoredLogLevelSource _coloredLogLevelSource;

    readonly IOptionsMonitor<LoggerFilterOptions> _filterOptions;

    public MyLab2ConsoleFormatter
        (
            IOptions<ConsoleFormatterOptions> consoleOptions,
            IOptions<SimpleConsoleFormatterOptions> simpleConsoleOptions,
            IOptions<MyLabFormatterOptions> mylabOptions,
            IOptionsMonitor<LoggerFilterOptions> filterOptions
        ) : base(FormatterName)
    {
        _options = mylabOptions.Value.JoinConsoleFormatterOptions(consoleOptions.Value, simpleConsoleOptions.Value);
        _coloredLogLevelSource = new ColoredLogLevelSource(_options);
        _filterOptions = filterOptions;
    }

    public override void Write<TState>(in LogEntry<TState> logEntry, IExternalScopeProvider? scopeProvider, TextWriter textWriter)
    {
        var msgBuilder = new StringBuilder();

        WriteHeader(logEntry, msgBuilder);

        var mylabLogState = PrepareLogState(logEntry);

        if(scopeProvider != null)
            EnrichLogState(mylabLogState, scopeProvider);

        FilterFacts(mylabLogState, logEntry.Category);
        
        WriteEntry(mylabLogState, msgBuilder);

        var fullMessage = msgBuilder.ToString();

        textWriter.WriteLine(fullMessage);
        _options.DebugWriter?.WriteLine(fullMessage);
    }

    private void WriteHeader<TState>(LogEntry<TState> logEntry, StringBuilder msgBuilder)
    {
        msgBuilder.Append($"[{GetTimeStamp()}] ");

        _coloredLogLevelSource.Write(msgBuilder, logEntry.LogLevel);
        msgBuilder.Append($": [{logEntry.Category}");

        if (logEntry.EventId.Id != 0)
            msgBuilder.Append($":{logEntry.EventId.Id}");
        msgBuilder.Append("] ");
    }

    string GetTimeStamp() => GetNow().ToString(_options.TimestampFormat ?? DefaultTimeStampFormat);

    DateTimeOffset GetNow() => _options.UseUtcTimestamp ? DateTimeOffset.UtcNow : DateTimeOffset.Now;

    void WriteEntry(in LogState logState, StringBuilder sb)
    {
        _options.DebugLogStateHandler?.Invoke(logState);

        var logStateWriter = new LogStateStringWriter
        {
            MessageOnly = _options.SingleLine is true
        };

        logStateWriter.Write(logState, sb);
    }

    private static LogState PrepareLogState<TState>(LogEntry<TState> logEntry)
    {
        if (logEntry.State is LogState mylabLogState)
        {
        }
        else
        {
            var msg = logEntry.Formatter(logEntry.State, null);
            mylabLogState = new LogState(msg);

            if (logEntry.Exception != null)
            {
                mylabLogState.Properties = new LogStateProperties
                {
                    Exception = ExceptionDto.Create(logEntry.Exception)
                };
            }
        }

        return mylabLogState;
    }

    private void EnrichLogState(LogState logState, IExternalScopeProvider scopeProvider)
    {
        var scopes = new List<object>();

        scopeProvider.ForEachScope((scope, state) =>
        {
            if(scope != null) state.Add(scope);
        }, scopes);

        foreach (var scopeEnricher in ScopeEnrichers)
        {
            scopeEnricher.Enrich(scopes, logState);
        }
    }

    void FilterFacts(LogState logState, string category)
    {
        var facts = logState.Properties?.Facts;
        if (facts == null)
            return;

        var minimumLevel = LoggerFilterLevelSelector.Select(_filterOptions.CurrentValue, category);
        var filtered = new LogFacts();

        foreach (var factPair in facts)
        {
            if (factPair.Value.Level == LogLevel.None || factPair.Value.Level >= minimumLevel)
                filtered.AddFact(factPair.Key, factPair.Value);
        }

        logState.Properties!.Facts = filtered.Count == 0 ? null : filtered;

        if (logState.Properties.Facts == null && logState.Properties.Exception == null)
            logState.Properties = null;
    }
}