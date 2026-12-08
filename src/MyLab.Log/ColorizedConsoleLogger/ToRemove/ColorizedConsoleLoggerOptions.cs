using Microsoft.Extensions.Logging.Console;

namespace MyLab.Log.ColorizedConsoleLogger.ToRemove;

/// <summary>
/// Settings for <see cref="ColorizedConsoleLoggerProvider"/>.
/// </summary>
public sealed class ColorizedConsoleLoggerOptions
{
    /// <summary>
    /// Format of the timestamp at the start of a record. The default is <c>HH:mm:ss.fff</c>.
    /// </summary>
    public string? TimestampFormat { get; set; }

    /// <summary>
    /// Writes the timestamp in UTC instead of local time.
    /// </summary>
    public bool UseUtcTimestamp { get; set; }

    /// <summary>
    /// Writes only the message line. The YAML block is omitted. Short facts stay on the message line.
    /// </summary>
    public bool SingleLine { get; set; }

    /// <summary>
    /// Controls ANSI color.
    /// <see cref="LoggerColorBehavior.Default"/> colors the process console when it is a terminal
    /// and writes a custom <see cref="TextWriter"/> as plain text.
    /// </summary>
    public LoggerColorBehavior ColorBehavior { get; set; } = LoggerColorBehavior.Default;

    /// <summary>
    /// Destination for records. When <c>null</c>, records go to the process console.
    /// </summary>
    public TextWriter? TextWriter { get; set; }
}
