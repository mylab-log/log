using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyLab.Log;
using MyLab.Log.Core;
using MyLab.Log.Formatters.MyLab2;
using MyLab.Log.XUnit;
using Xunit.Abstractions;

namespace UnitTests.Formatters.MyLab2;

public class MyLab2ConsoleFormatterBehavior(ITestOutputHelper output)
{
    [Fact]
    public void ShouldCaptureStringMessageAsLogState()
    {
        // Arrange
        const string message = "My message for You!";

        LogState? captured = null;
        var provider = CreateServices(state => captured = state);
        var logger = provider.GetRequiredService<ILogger<MyLab2ConsoleFormatterBehavior>>();

        // Act
        logger.LogInformation(message);

        provider.Dispose();

        // Assert
        Assert.NotNull(captured);
        Assert.Equal(message, captured.Message);
        Assert.Null(captured.Properties);
    }

    [Fact]
    public void ShouldCaptureMessageAndExceptionAsLogState()
    {
        // Arrange
        const string message = "This is Error!";
        const string exceptionMessage = "Invalid operation occured";

        var exception = TestTools.Capture(() => throw new InvalidOperationException(exceptionMessage));
        LogState? captured = null;
        var provider = CreateServices(state => captured = state);
        var logger = provider.GetRequiredService<ILogger<MyLab2ConsoleFormatterBehavior>>();

        // Act
        logger.LogError(exception, message);

        provider.Dispose();

        var capturedException = captured?.Properties?.Exception;

        // Assert
        Assert.NotNull(captured);
        Assert.Equal(message, captured.Message);
        Assert.NotNull(captured.Properties);
        Assert.Null(captured.Properties.Facts);
        Assert.NotNull(capturedException);
        Assert.Equal(exceptionMessage, capturedException.Message);
        Assert.Equal(exception.GetType().FullName, capturedException.Type);
        Assert.Equal(exception.StackTrace, capturedException.StackTrace);
    }

    ServiceProvider CreateServices(Action<LogState> handler)
    {
        var services = new ServiceCollection();
        services.AddLogging(c => c
            .AddMyLabConsole()
            .AddXUnit(output));
        services.Configure<MyLabFormatterOptions>(options =>
        {
            options.DebugLogStateHandler = handler;
        });

        return services.BuildServiceProvider();
    }
}
