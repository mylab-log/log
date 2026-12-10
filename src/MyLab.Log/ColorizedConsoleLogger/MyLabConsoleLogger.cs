using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging.Console;
using Microsoft.Extensions.Options;
using MyLab.Log.Core;
using MyLab.Log.Formatters.MyLab2;
using MyLab.Log.Logging;
using Spectre.Console;

namespace MyLab.Log.ColorizedConsoleLogger;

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

        var colorizing = GetColorizing();
        var msgBuilder = new LogMessageBuilder<TState>(entry, mylabOpts, colorizing);

        var minimumLevel = LoggerFilterLevelSelector.Select(filterOpts, categoryName);

        var messageStr = msgBuilder.Build(minimumLevel, scopeProviderAccessor(), out var logState);

        mylabOpts.DebugLogStateHandler?.Invoke(logState);

        if (mylabOpts.DebugWriter != null)
        {
            var debugMsgBuilder = new LogMessageBuilder<TState>(entry, mylabOpts, Colorizing.Disabled);
            var debugMessage = debugMsgBuilder.Build(minimumLevel, scopeProviderAccessor(), out _);
            mylabOpts.DebugWriter.Write(debugMessage);
        }

        if (colorizing.Enabled)
            AnsiConsole.MarkupLine(messageStr);
        else
            AnsiConsole.WriteLine(messageStr);
    }

    public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;

    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => scopeProviderAccessor()?.Push(state);

    Colorizing GetColorizing()
    {
        bool shouldColorize = options.CurrentValue.ColorBehavior switch 
        {
            LoggerColorBehavior.Enabled => true,
            LoggerColorBehavior.Disabled => false,
            LoggerColorBehavior.Default => !Console.IsOutputRedirected,
            _ => false
        };

        return new Colorizing(shouldColorize);
    }
}