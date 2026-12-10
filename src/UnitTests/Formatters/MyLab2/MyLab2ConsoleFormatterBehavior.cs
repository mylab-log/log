using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;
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
        Assert.Empty(captured.Properties.Facts);
        Assert.Null(captured.Properties.Exception);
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
        Assert.Empty(captured.Properties.Facts);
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

        var scopeFacts = new LogFactCollection
        {
            new LogFact(userName, userValue),
            new LogFact(cityName, cityValue)
        };
        LogState? captured = null;
        var provider = CreateServices(state => captured = state);
        var logger = provider.GetRequiredService<ILogger<MyLab2ConsoleFormatterBehavior>>();
        using var scope = logger.BeginScope(scopeFacts);

        // Act
        logger.LogInformation(message);

        provider.Dispose();

        var facts = captured?.Properties.Facts;
        var users = facts?.WhereWithNameOrDefault(userName).ToArray();
        var cities = facts?.WhereWithNameOrDefault(cityName).ToArray();

        // Assert
        Assert.NotNull(captured);
        Assert.Equal(message, captured.Message);
        Assert.NotNull(facts);
        Assert.Equal(2, facts.Count);
        Assert.NotNull(users);
        Assert.Single(users);
        Assert.Equal(userValue, users[0].Value);
        Assert.NotNull(cities);
        Assert.Single(cities);
        Assert.Equal(cityValue, cities[0].Value);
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

        var scopeFacts = new LogFactCollection
        {
            new LogFact(userName, userValue),
            new LogFact(cityName, cityValue)
        };
        LogState? captured = null;
        var provider = CreateServices(state => captured = state);
        var scopeLogger = provider.GetRequiredService<ILogger<ScopeCategory>>();
        var logLogger = provider.GetRequiredService<ILogger<LogCategory>>();
        using var scope = scopeLogger.BeginScope(scopeFacts);

        // Act
        logLogger.LogInformation(message);

        provider.Dispose();

        var facts = captured?.Properties?.Facts;
        var users = facts?.WhereWithNameOrDefault(userName).ToArray();
        var cities = facts?.WhereWithNameOrDefault(cityName).ToArray();

        // Assert
        Assert.NotNull(captured);
        Assert.Equal(message, captured.Message);
        Assert.NotNull(facts);
        Assert.Equal(2, facts.Count);
        Assert.NotNull(users);
        Assert.Single(users);
        Assert.Equal(userValue, users[0].Value);
        Assert.NotNull(cities);
        Assert.Single(cities);
        Assert.Equal(cityValue, cities[0].Value);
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

        var scopeFacts = new LogFactCollection
        {
            new LogFact(debugName, debugValue, LogLevel.Debug),
            new LogFact(warningName, warningValue, LogLevel.Warning),
            new LogFact(plainName, plainValue)
        };
        LogState? captured = null;
        var provider = CreateServices(state => captured = state, LogLevel.Warning);
        var logger = provider.GetRequiredService<ILogger<MyLab2ConsoleFormatterBehavior>>();
        using var scope = logger.BeginScope(scopeFacts);

        // Act
        logger.LogWarning(message);

        provider.Dispose();

        var facts = captured?.Properties.Facts;
        var warning = facts?.SingleByNameOrDefault(warningName);
        var plain = facts?.SingleByNameOrDefault(plainName);

        // Assert
        Assert.NotNull(captured);
        Assert.Equal(message, captured.Message);
        Assert.NotNull(facts);
        Assert.Equal(2, facts.Count);
        Assert.NotNull(warning);
        Assert.Equal(warningValue, warning.Value);
        Assert.NotNull(plain);
        Assert.Equal(plainValue, plain.Value);
        Assert.DoesNotContain(facts, fact => fact.Name == debugName);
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

        var logState = new LogState(message);
        logState.Properties.Facts.Add(new LogFact(debugName, debugValue, LogLevel.Debug));
        logState.Properties.Facts.Add(new LogFact(errorName, errorValue, LogLevel.Error));
        LogState? captured = null;
        var provider = CreateServices(state => captured = state, LogLevel.Warning);
        var logger = provider.GetRequiredService<ILogger<MyLab2ConsoleFormatterBehavior>>();

        // Act
        logger.Log(LogLevel.Warning, 0, logState, null, (state, _) => state.Message);

        provider.Dispose();

        var capturedFacts = captured?.Properties.Facts;
        var error = capturedFacts?.SingleByNameOrDefault(errorName);

        // Assert
        Assert.NotNull(captured);
        Assert.Equal(message, captured.Message);
        Assert.NotNull(capturedFacts);
        Assert.Single(capturedFacts);
        Assert.NotNull(error);
        Assert.Equal(errorValue, error.Value);
        Assert.DoesNotContain(capturedFacts, fact => fact.Name == debugName);
    }

    [Fact]
    public void ShouldUseCategoryLoggingLevelWhenFilteringFacts()
    {
        // Arrange
        const string message = "My message for You!";
        const string factName = "details";
        const string factValue = "payload";

        var scopeFacts = new LogFactCollection
        {
            new LogFact(factName, factValue, LogLevel.Debug)
        };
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

        var facts = captured?.Properties.Facts;
        var capturedDetail = facts?.SingleByNameOrDefault(factName);

        // Assert
        Assert.NotNull(captured);
        Assert.Equal(message, captured.Message);
        Assert.NotNull(facts);
        Assert.Single(facts);
        Assert.NotNull(capturedDetail);
        Assert.Equal(factValue, capturedDetail.Value);
        Assert.Equal(LogLevel.Debug, capturedDetail.Level);
    }

    [Fact]
    public void ShouldWriteMessageWithMarkupCharactersWhenColorIsDisabled()
    {
        // Arrange
        const string message = "see [docs] at 12:00";

        LogState? captured = null;
        var provider = CreateServices(state => captured = state);
        var logger = provider.GetRequiredService<ILogger<MyLab2ConsoleFormatterBehavior>>();

        // Act
        var error = Record.Exception(() => logger.LogInformation(message));

        provider.Dispose();

        // Assert
        Assert.Null(error);
        Assert.NotNull(captured);
        Assert.Equal(message, captured.Message);
    }

    [Fact]
    public void ShouldWriteMessageWithMarkupCharactersWhenColorIsEnabled()
    {
        // Arrange
        const string message = "see [docs] at 12:00";

        LogState? captured = null;
        var provider = CreateServices(
            state => captured = state,
            configureOptions: options => options.ColorBehavior = LoggerColorBehavior.Enabled);
        var logger = provider.GetRequiredService<ILogger<MyLab2ConsoleFormatterBehavior>>();

        // Act
        var error = Record.Exception(() => logger.LogInformation(message));

        provider.Dispose();

        // Assert
        Assert.Null(error);
        Assert.NotNull(captured);
        Assert.Equal(message, captured.Message);
    }
}
