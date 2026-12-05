using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyLab.Log;
using MyLab.Log.Core;
using MyLab.Log.Formatters.MyLab2;
using MyLab.Log.XUnit;
using Xunit.Abstractions;

namespace UnitTests.Formatters.MyLab2;

public partial class MyLab2ConsoleFormatterBehavior(ITestOutputHelper output)
{
    ServiceProvider CreateServices(
        Action<LogState> handler,
        LogLevel? minimumLevel = null,
        Action<ILoggingBuilder>? configureLogging = null)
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
        services.Configure<MyLabFormatterOptions>(options =>
        {
            options.DebugLogStateHandler = handler;
        });

        return services.BuildServiceProvider();
    }

    sealed class ScopeCategory;

    sealed class LogCategory;
}
