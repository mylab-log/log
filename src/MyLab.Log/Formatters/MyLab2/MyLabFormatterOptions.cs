using Microsoft.Extensions.Logging.Console;
using MyLab.Log.Core;

namespace MyLab.Log.Formatters.MyLab2;

public class MyLabFormatterOptions : ConsoleFormatterOptions
{
    public TextWriter? DebugWriter { get; set; }
    public Action<LogState>? DebugLogStateHandler;
    public LoggerColorBehavior? ColorBehavior { get; set; }
    public bool? SingleLine{ get; set; }

    public MyLabFormatterOptions JoinConsoleFormatterOptions
    (
        ConsoleFormatterOptions consoleFormatterOptions,
        SimpleConsoleFormatterOptions simpleConsoleFormatterOptions
    )
    {
        return new MyLabFormatterOptions
        {
            DebugWriter = DebugWriter,
            DebugLogStateHandler = DebugLogStateHandler,
            IncludeScopes = IncludeScopes || consoleFormatterOptions.IncludeScopes,
            TimestampFormat = TimestampFormat ?? consoleFormatterOptions.TimestampFormat,
            UseUtcTimestamp = UseUtcTimestamp || consoleFormatterOptions.UseUtcTimestamp,
            ColorBehavior = ColorBehavior ?? simpleConsoleFormatterOptions.ColorBehavior,
            SingleLine = SingleLine ?? simpleConsoleFormatterOptions.SingleLine
        };
    }
}