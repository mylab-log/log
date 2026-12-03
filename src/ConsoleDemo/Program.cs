using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyLab.Log.Formatters.MyLab2;

WriteLog(l => l
    .AddConsole(o => o.FormatterName = MyLab2ConsoleFormatter.FormatterName)
    .AddConsoleFormatter<MyLab2ConsoleFormatter, MyLabFormatterOptions>()
);
//WriteLog(l => l.AddConsole(o => o.FormatterName = ConsoleFormatterNames.Systemd));
//WriteLog(l => l.AddConsole(o => o.FormatterName = ConsoleFormatterNames.Json));

await Task.Delay(1000);

void WriteLog(Action<ILoggingBuilder> configure)
{
    var sb = new ServiceCollection()
        .AddLogging(configure)
        .BuildServiceProvider();

    var logger = sb.GetRequiredService<ILogger<LogCat>>();

    var eventId = new EventId(1000, "Some event");
    logger.LogInformation(eventId, "My message for You!");

    var errorId = new EventId(2000, "Some error");
    Exception exception;
    try
    {
        throw new InvalidOperationException("Invalid operation occured");
    }
    catch (Exception e)
    {
        exception = e;
    }

    logger.LogError(errorId, exception, "This is Error!\n And second string of description");

    logger.LogWarning("My warning for You!");
}

class LogCat;
