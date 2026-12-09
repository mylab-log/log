using Microsoft.Extensions.Logging.Console;
using MyLab.Log.Core;

namespace MyLab.Log.ColorizedConsoleLogger;

public class MyLabLogOptions
{
    public TextWriter? DebugWriter { get; set; }
    public Action<LogState>? DebugLogStateHandler { get; set; }
    public LoggerColorBehavior ColorBehavior { get; set; } = LoggerColorBehavior.Default;
    public bool OmitDetails { get; set; } = false;
    public string? TimestampFormat { get; set; }
    public bool UseUtcTimestamp { get; set; } = false;
}