using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyLab.Log.Fluent;
using MyLab.Log.XUnit;

namespace UnitTests.Fluent;

public partial class FluentLoggerBehavior
{
    IFluentLogger CreateLogger() =>
        CreateServices()
            .BuildServiceProvider()
            .GetRequiredService<IFluentLogger<FluentLoggerBehavior>>();

    IServiceCollection CreateServices() =>
        new ServiceCollection()
            .AddLogging(logging => logging
                .AddMyLabConsole()
                .AddXUnit(output))
            .AddFluentLoggger();
}