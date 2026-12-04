using Microsoft.Extensions.Logging;
using MyLab.Log.Formatters.MyLab2;

namespace MyLab.Log;

/// <summary>
/// Extensions for <see cref="ILoggingBuilder"/>
/// </summary>
public static class LoggingBuilderExtensions
{
    /// <summary>
    /// Adds MyLab console logger
    /// </summary>
    public static ILoggingBuilder AddMyLabConsole(this ILoggingBuilder loggingBuilder)
    {
        return loggingBuilder
            .AddConsole(options => options.FormatterName = MyLab2ConsoleFormatter.FormatterName)
            .AddConsoleFormatter<MyLab2ConsoleFormatter, MyLabFormatterOptions>();
    }
}
