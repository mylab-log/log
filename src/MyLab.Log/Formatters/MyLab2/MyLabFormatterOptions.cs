using Microsoft.Extensions.Logging.Console;
using MyLab.Log.Core;

namespace MyLab.Log.Formatters.MyLab2;

public class MyLabFormatterOptions
{
    public TextWriter? DebugWriter { get; set; }
    public Action<LogState>? DebugLogStateHandler;
    public LoggerColorBehavior ColorBehavior { get; set; } = LoggerColorBehavior.Default;
    public bool OmitDetails { get; set; } = false;
}