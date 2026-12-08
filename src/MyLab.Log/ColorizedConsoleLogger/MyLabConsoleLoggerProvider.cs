using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging.Console;
using Microsoft.Extensions.Options;
using MyLab.Log.Core;
using MyLab.Log.Formatters.MyLab2;
using MyLab.Log.Logging;
using Spectre.Console;

namespace MyLab.Log.ColorizedConsoleLogger;

[ProviderAlias("MyLab   ")]
class MyLabConsoleLoggerProvider
(
    IOptionsMonitor<MyLabLogOptions> options,
    IOptionsMonitor<LoggerFilterOptions> filterOptions
) : ILoggerProvider, ISupportExternalScope
{
    IExternalScopeProvider? _scopeProvider;

    public ILogger CreateLogger(string categoryName)
    {
        return new MyLabConsoleLogger
            (
                categoryName, 
                () => _scopeProvider, 
                options,
                filterOptions
            );
    }

    public void Dispose() { }
    public void SetScopeProvider(IExternalScopeProvider scopeProvider) => _scopeProvider = scopeProvider;
}

class MyLabConsoleLogger
(
    string categoryName, 
    ExternalScopeProviderAccessor scopeProviderAccessor,
    IOptionsMonitor<MyLabLogOptions> options,
    IOptionsMonitor<LoggerFilterOptions> filterOptions
) : ILogger
{
    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        var mylabOpts = options.CurrentValue;
        var filterOpts = filterOptions.CurrentValue;

        var entry = new LogEntry<TState>(logLevel, categoryName, eventId, state, exception, formatter);
        var msgBuilder = new LogMessageBuilder<TState>(entry, mylabOpts);

        var minimumLevel = LoggerFilterLevelSelector.Select(filterOpts, categoryName);

        var messageStr = msgBuilder.Build(minimumLevel, scopeProviderAccessor(), out var logState);

        mylabOpts.DebugLogStateHandler?.Invoke(logState);
        mylabOpts.DebugWriter?.Write(messageStr);

        AnsiConsole.MarkupLine(messageStr);
    }

    public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => scopeProviderAccessor()?.Push(state);
}

delegate IExternalScopeProvider? ExternalScopeProviderAccessor();

public class MyLabLogOptions
{
    public TextWriter? DebugWriter { get; set; }
    public Action<LogState>? DebugLogStateHandler { get; set; }
    public LoggerColorBehavior ColorBehavior { get; set; } = LoggerColorBehavior.Default;
    public bool OmitDetails { get; set; } = false;
    public string? TimestampFormat { get; set; }
    public bool UseUtcTimestamp { get; set; } = false;
}