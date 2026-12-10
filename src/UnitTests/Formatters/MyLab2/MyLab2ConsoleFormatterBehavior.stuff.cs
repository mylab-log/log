using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;
using MyLab.Log.ColorizedConsoleLogger;
using MyLab.Log.Core;
using MyLab.Log.XUnit;
using Xunit.Abstractions;

namespace UnitTests.Formatters.MyLab2;

public partial class MyLab2ConsoleFormatterBehavior(ITestOutputHelper output)
{
    ServiceProvider CreateServices(
        Action<LogState> handler,
        LogLevel? minimumLevel = null,
        Action<ILoggingBuilder>? configureLogging = null,
        Action<MyLabLogOptions>? configureOptions = null)
    {
        var services = new ServiceCollection();
        services.AddLogging(logging =>
        {
            logging
                .AddMyLabConsole()
                .AddXUnit(output);

            if (minimumLevel.HasValue)
                logging.SetMinimumLevel(minimumLevel.Value);

            configureLogging?.Invoke(logging);
        });
        services.Configure<MyLabLogOptions>(options =>
        {
            options.DebugLogStateHandler = handler;
            options.ColorBehavior = LoggerColorBehavior.Disabled;
            configureOptions?.Invoke(options);
        });

        return services.BuildServiceProvider();
    }

    sealed class ScopeCategory;

    sealed class LogCategory;
}
