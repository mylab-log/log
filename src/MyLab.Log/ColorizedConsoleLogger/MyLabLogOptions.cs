using Microsoft.Extensions.Logging.Console;
using MyLab.Log.Core;

namespace MyLab.Log.ColorizedConsoleLogger;

/// <summary>
/// Options of the MyLab console logger.
/// </summary>
public class MyLabLogOptions
{
    /// <summary>
    /// Receives the same log line as the console, without color markup.
    /// </summary>
    public TextWriter? DebugWriter { get; set; }

    /// <summary>
    /// Called with the built <see cref="LogState"/> before the line is written.
    /// </summary>
    public Action<LogState>? DebugLogStateHandler { get; set; }

    /// <summary>
    /// Controls whether console output is colorized.
    /// </summary>
    public LoggerColorBehavior ColorBehavior { get; set; } = LoggerColorBehavior.Default;

    /// <summary>
    /// Skips the YAML block under the message. Short facts stay on the message line.
    /// </summary>
    public bool OmitDetails { get; set; } = false;

    /// <summary>
    /// Timestamp format in the line header. The default is <c>HH:mm:ss.fff</c>.
    /// </summary>
    public string? TimestampFormat { get; set; }

    /// <summary>
    /// Writes the header timestamp in UTC. Local time is used when this is <see langword="false"/>.
    /// </summary>
    public bool UseUtcTimestamp { get; set; } = false;
}