using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging.Console;
using Microsoft.Extensions.Options;
using MyLab.Log.Logging;
using Spectre.Console;

namespace MyLab.Log.ColorizedConsoleLogger.ToRemove;

/// <summary>
/// Provides <see cref="ColorizedConsoleLogger"/> instances.
/// </summary>
[ProviderAlias(Alias)]
public sealed class ColorizedConsoleLoggerProvider : ILoggerProvider, ISupportExternalScope, IDisposable
{
    /// <summary>
    /// Configuration section and filter alias.
    /// </summary>
    public const string Alias = "ColorizedConsole";

    static readonly string ProviderFullName = typeof(ColorizedConsoleLoggerProvider).FullName!;

    readonly IOptionsMonitor<ColorizedConsoleLoggerOptions> _options;
    readonly IOptionsMonitor<LoggerFilterOptions> _filterOptions;
    readonly ConcurrentDictionary<string, ColorizedConsoleLogger> _loggers = new(StringComparer.Ordinal);
    readonly object _writeLock = new();

    volatile IExternalScopeProvider? _scopeProvider;
    IAnsiConsole? _processConsole;
    TextWriter? _writer;
    IAnsiConsole? _writerConsole;
    bool _writerColor;

    public ColorizedConsoleLoggerProvider(
        IOptionsMonitor<ColorizedConsoleLoggerOptions> options,
        IOptionsMonitor<LoggerFilterOptions> filterOptions)
    {
        _options = options;
        _filterOptions = filterOptions;
    }

    internal IExternalScopeProvider? ScopeProvider => _scopeProvider;

    /// <inheritdoc />
    public ILogger CreateLogger(string categoryName)
        => _loggers.GetOrAdd(
            categoryName,
            static (name, provider) => new ColorizedConsoleLogger(name, provider),
            this);

    /// <inheritdoc />
    public void SetScopeProvider(IExternalScopeProvider scopeProvider)
        => _scopeProvider = scopeProvider;

    /// <inheritdoc />
    public void Dispose() => _loggers.Clear();

    internal void Write<TState>(
        LogLevel logLevel,
        string category,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        var options = _options.CurrentValue;
        var entry = new LogEntry<TState>(logLevel, category, eventId, state, exception, formatter);
        var minimumFactLevel = LoggerFilterLevelSelector.Select(
            _filterOptions.CurrentValue,
            category,
            ProviderFullName,
            Alias);
        var logState = LogEntryStateFactory.Create(entry, _scopeProvider, minimumFactLevel);
        var now = options.UseUtcTimestamp ? DateTimeOffset.UtcNow : DateTimeOffset.Now;
        var markup = ColorizedConsoleMarkup.Build(logLevel, category, eventId, logState, options, now);

        lock (_writeLock)
        {
            var console = GetConsole(options);
            if (UseColor(options, console))
                console.MarkupLine(markup);
            else
                console.WriteLine(Markup.Remove(markup));
        }
    }

    internal void WriteFailure(Exception exception)
    {
        try
        {
            lock (_writeLock)
            {
                var console = GetConsole(_options.CurrentValue);
                console.WriteLine("fail: log record was not written: " + exception.Message);
            }
        }
        catch (Exception)
        {
            // A logger must not throw back into the application.
        }
    }

    IAnsiConsole GetConsole(ColorizedConsoleLoggerOptions options)
    {
        if (options.TextWriter == null)
            return _processConsole ??= CreateProcessConsole();

        var color = options.ColorBehavior == LoggerColorBehavior.Enabled;
        if (ReferenceEquals(options.TextWriter, _writer) && _writerConsole != null && _writerColor == color)
            return _writerConsole;

        _writer = options.TextWriter;
        _writerColor = color;
        _writerConsole = CreateWriterConsole(options.TextWriter, color);
        return _writerConsole;
    }

    static IAnsiConsole CreateProcessConsole()
    {
        var console = AnsiConsole.Create(new AnsiConsoleSettings
        {
            Out = new AnsiConsoleOutput(Console.Out),
            Interactive = InteractionSupport.No
        });
        console.Profile.Width = 4096;
        return console;
    }

    static IAnsiConsole CreateWriterConsole(TextWriter writer, bool color)
    {
        var console = AnsiConsole.Create(new AnsiConsoleSettings
        {
            Out = new AnsiConsoleOutput(writer),
            Interactive = InteractionSupport.No,
            Ansi = color ? AnsiSupport.Yes : AnsiSupport.No,
            ColorSystem = color ? ColorSystemSupport.TrueColor : ColorSystemSupport.NoColors
        });
        console.Profile.Width = 4096;
        return console;
    }

    static bool UseColor(ColorizedConsoleLoggerOptions options, IAnsiConsole console)
    {
        if (options.ColorBehavior == LoggerColorBehavior.Disabled)
            return false;

        if (options.ColorBehavior == LoggerColorBehavior.Enabled)
            return true;

        if (options.TextWriter != null || IsOutputRedirected())
            return false;

        return console.Profile.Supports(ColorSystem.Legacy);
    }

    static bool IsOutputRedirected()
    {
        try
        {
            return Console.IsOutputRedirected;
        }
        catch (IOException)
        {
            return true;
        }
    }
}
