using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyLab.Log.Core;

namespace UnitTests.Formatters.MyLab2;

public partial class MyLab2ConsoleFormatterBehavior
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

    [Fact]
    public void ShouldTransferScopeFactsIntoLogState()
    {
        // Arrange
        const string message = "My message for You!";
        const string userName = "user";
        const string userValue = "ann";
        const string cityName = "city";
        const string cityValue = "rome";

        var scopeFacts = new LogFacts();
        scopeFacts.AddFact(userName, LogFactValue.CreateSimple(userValue));
        scopeFacts.AddFact(cityName, LogFactValue.CreateSimple(cityValue));
        LogState? captured = null;
        var provider = CreateServices(state => captured = state);
        var logger = provider.GetRequiredService<ILogger<MyLab2ConsoleFormatterBehavior>>();
        using var scope = logger.BeginScope(scopeFacts);

        // Act
        logger.LogInformation(message);

        provider.Dispose();

        var facts = captured?.Properties?.Facts;
        var user = facts?[userName];
        var city = facts?[cityName];

        // Assert
        Assert.NotNull(captured);
        Assert.Equal(message, captured.Message);
        Assert.NotNull(facts);
        Assert.Equal(2, facts.Count);
        Assert.NotNull(user);
        Assert.False(user.IsArray);
        Assert.Equal(userValue, user.Value);
        Assert.NotNull(city);
        Assert.False(city.IsArray);
        Assert.Equal(cityValue, city.Value);
    }

    [Fact]
    public void ShouldTransferScopeFactsIntoLogStateWhenLoggerCategoryDiffers()
    {
        // Arrange
        const string message = "My message for You!";
        const string userName = "user";
        const string userValue = "ann";
        const string cityName = "city";
        const string cityValue = "rome";

        var scopeFacts = new LogFacts();
        scopeFacts.AddFact(userName, LogFactValue.CreateSimple(userValue));
        scopeFacts.AddFact(cityName, LogFactValue.CreateSimple(cityValue));
        LogState? captured = null;
        var provider = CreateServices(state => captured = state);
        var scopeLogger = provider.GetRequiredService<ILogger<ScopeCategory>>();
        var logLogger = provider.GetRequiredService<ILogger<LogCategory>>();
        using var scope = scopeLogger.BeginScope(scopeFacts);

        // Act
        logLogger.LogInformation(message);

        provider.Dispose();

        var facts = captured?.Properties?.Facts;
        var user = facts?[userName];
        var city = facts?[cityName];

        // Assert
        Assert.NotNull(captured);
        Assert.Equal(message, captured.Message);
        Assert.NotNull(facts);
        Assert.Equal(2, facts.Count);
        Assert.NotNull(user);
        Assert.False(user.IsArray);
        Assert.Equal(userValue, user.Value);
        Assert.NotNull(city);
        Assert.False(city.IsArray);
        Assert.Equal(cityValue, city.Value);
    }
}
