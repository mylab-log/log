using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyLab.Log.Core;
using MyLab.Log.ExceptionModel;
using MyLab.Log.Formatters.MyLab2;
using Ns1.Ns2.Ns3;

WriteLog(l => l
    .AddConsole(o => o.FormatterName = MyLab2ConsoleFormatter.FormatterName)
    .AddConsoleFormatter<MyLab2ConsoleFormatter, MyLabFormatterOptions>()
    //.AddFilter(null, LogLevel.Debug)
);
//WriteLog(l => l.AddSimpleConsole(o =>
//{
//    o.IncludeScopes = true;
//}));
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
        var logdata = new ExceptionLogData(e);
        logdata.AddFact(new LogFact("exception-fact", "foo"));
        logdata.AddFact(new LogFact("item-id", 123));
        logdata.AddFact(new LogFact("item-id", new { firstnode=1, Prefix = 10, front = 0}));

        exception = e;
    }

    var logState = new LogState("This is Error!\n And second string of description")
    {
        Properties = 
        {
            Exception = exception,
            Facts = 
            {
                new LogFact("item-id", 123),
                new LogFact("user-name", "foo-user"),
                new LogFact("debug-fact", "Debug level fact", LogLevel.Debug)
            }
        }
    };

    logger.Log(LogLevel.Error, errorId, logState, exception, LogStateFormatter.Func);

    using (logger.BeginScope("My custom msg"))
    {
        logger.LogWarning("My warning for You!");
    }

    logger.LogWarning("My warning for You - 2!");
}

namespace Ns1.Ns2.Ns3
{
    class LogCat;
}