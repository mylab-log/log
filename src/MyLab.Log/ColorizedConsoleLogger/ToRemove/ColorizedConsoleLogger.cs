using Microsoft.Extensions.Logging;

namespace MyLab.Log.ColorizedConsoleLogger.ToRemove;

/// <summary>
/// Writes log records to the console through Spectre.Console.
/// </summary>
public sealed class ColorizedConsoleLogger : ILogger
{
    readonly string _category;
    readonly ColorizedConsoleLoggerProvider _provider;

    internal ColorizedConsoleLogger(string category, ColorizedConsoleLoggerProvider provider)
    {
        _category = category;
        _provider = provider;
    }

    /// <inheritdoc />
    public IDisposable BeginScope<TState>(TState state) where TState : notnull
        => _provider.ScopeProvider?.Push(state) ?? NullScope.Instance;

    /// <inheritdoc />
    public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;

    /// <inheritdoc />
    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel))
            return;

        ArgumentNullException.ThrowIfNull(formatter);

        try
        {
            _provider.Write(logLevel, _category, eventId, state, exception, formatter);
        }
        catch (Exception writeError)
        {
            _provider.WriteFailure(writeError);
        }
    }

    sealed class NullScope : IDisposable
    {
        public static readonly NullScope Instance = new();

        public void Dispose()
        {
        }
    }
}
