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
        scopeFacts.AddFact(userName, LogFact.CreateSimple(userValue));
        scopeFacts.AddFact(cityName, LogFact.CreateSimple(cityValue));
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
        scopeFacts.AddFact(userName, LogFact.CreateSimple(userValue));
        scopeFacts.AddFact(cityName, LogFact.CreateSimple(cityValue));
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

    [Fact]
    public void ShouldOmitScopeFactsBelowConfiguredLoggingLevel()
    {
        // Arrange
        const string message = "My message for You!";
        const string debugName = "trace-id";
        const string debugValue = "dbg";
        const string warningName = "user";
        const string warningValue = "ann";
        const string plainName = "city";
        const string plainValue = "rome";

        var debugFact = LogFact.CreateSimple(debugValue);
        debugFact.Level = LogLevel.Debug;
        var warningFact = LogFact.CreateSimple(warningValue);
        warningFact.Level = LogLevel.Warning;
        var plainFact = LogFact.CreateSimple(plainValue);

        var scopeFacts = new LogFacts();
        scopeFacts.AddFact(debugName, debugFact);
        scopeFacts.AddFact(warningName, warningFact);
        scopeFacts.AddFact(plainName, plainFact);
        LogState? captured = null;
        var provider = CreateServices(state => captured = state, LogLevel.Warning);
        var logger = provider.GetRequiredService<ILogger<MyLab2ConsoleFormatterBehavior>>();
        using var scope = logger.BeginScope(scopeFacts);

        // Act
        logger.LogWarning(message);

        provider.Dispose();

        var facts = captured?.Properties?.Facts;
        var warning = facts?[warningName];
        var plain = facts?[plainName];

        // Assert
        Assert.NotNull(captured);
        Assert.Equal(message, captured.Message);
        Assert.NotNull(facts);
        Assert.Equal(2, facts.Count);
        Assert.NotNull(warning);
        Assert.Equal(warningValue, warning.Value);
        Assert.NotNull(plain);
        Assert.Equal(plainValue, plain.Value);
        Assert.DoesNotContain(facts, fact => fact.Key == debugName);
    }

    [Fact]
    public void ShouldOmitEmbeddedFactsBelowConfiguredLoggingLevel()
    {
        // Arrange
        const string message = "My message for You!";
        const string debugName = "trace-id";
        const string debugValue = "dbg";
        const string errorName = "user";
        const string errorValue = "ann";

        var debugFact = LogFact.CreateSimple(debugValue);
        debugFact.Level = LogLevel.Debug;
        var errorFact = LogFact.CreateSimple(errorValue);
        errorFact.Level = LogLevel.Error;

        var facts = new LogFacts();
        facts.AddFact(debugName, debugFact);
        facts.AddFact(errorName, errorFact);
        var logState = new LogState(message)
        {
            Properties = new LogStateProperties
            {
                Facts = facts
            }
        };
        LogState? captured = null;
        var provider = CreateServices(state => captured = state, LogLevel.Warning);
        var logger = provider.GetRequiredService<ILogger<MyLab2ConsoleFormatterBehavior>>();

        // Act
        logger.Log(LogLevel.Warning, 0, logState, null, (state, _) => state.Message);

        provider.Dispose();

        var capturedFacts = captured?.Properties?.Facts;
        var error = capturedFacts?[errorName];

        // Assert
        Assert.NotNull(captured);
        Assert.Equal(message, captured.Message);
        Assert.NotNull(capturedFacts);
        Assert.Single(capturedFacts);
        Assert.NotNull(error);
        Assert.Equal(errorValue, error.Value);
        Assert.DoesNotContain(capturedFacts, fact => fact.Key == debugName);
    }

    [Fact]
    public void ShouldUseCategoryLoggingLevelWhenFilteringFacts()
    {
        // Arrange
        const string message = "My message for You!";
        const string factName = "details";
        const string factValue = "payload";

        var detail = LogFact.CreateSimple(factValue);
        detail.Level = LogLevel.Debug;

        var scopeFacts = new LogFacts();
        scopeFacts.AddFact(factName, detail);
        LogState? captured = null;
        var category = typeof(MyLab2ConsoleFormatterBehavior).FullName!;
        var provider = CreateServices(
            state => captured = state,
            LogLevel.Warning,
            logging => logging.AddFilter(category, LogLevel.Debug));
        var logger = provider.GetRequiredService<ILogger<MyLab2ConsoleFormatterBehavior>>();
        using var scope = logger.BeginScope(scopeFacts);

        // Act
        logger.LogDebug(message);

        provider.Dispose();

        var facts = captured?.Properties?.Facts;
        var capturedDetail = facts?[factName];

        // Assert
        Assert.NotNull(captured);
        Assert.Equal(message, captured.Message);
        Assert.NotNull(facts);
        Assert.Single(facts);
        Assert.NotNull(capturedDetail);
        Assert.Equal(factValue, capturedDetail.Value);
        Assert.Equal(LogLevel.Debug, capturedDetail.Level);
    }
}
