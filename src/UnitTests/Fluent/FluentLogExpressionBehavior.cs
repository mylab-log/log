using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using MyLab.Log.Core;
using MyLab.Log.ExceptionModel;
using MyLab.Log.Fluent;
using MyLab.Log.Formatters.MyLab2;
using System.Linq.Expressions;

namespace UnitTests.Fluent;

public class FluentLogExpressionBehavior
{
    [Fact]
    public void ShouldReplaceEventId()
    {
        // Arrange
        const int eventNumber = 42;
        const string eventName = "updated";

        var current = CreateCurrent();
        var eventId = new EventId(eventNumber, eventName);
        var originalEventId = current.EventId;

        // Act
        var updated = current.WithId(eventId);

        // Assert
        Assert.NotSame(current, updated);
        Assert.NotEqual(current, updated);
        Assert.Equal(eventId, updated.EventId);
        Assert.Equal(originalEventId, current.EventId);
        Assert.Same(current.Logger, updated.Logger);
        Assert.Equal(current.Message, updated.Message);
        Assert.Equal(current.Level, updated.Level);
        Assert.Same(current.Exception, updated.Exception);
        Assert.Same(current.Facts, updated.Facts);
    }

    [Fact]
    public void ShouldAddConditionWhenNoneExist()
    {
        // Arrange
        const string condition = "ready";

        var current = CreateCurrent();

        // Act
        var updated = current.AndFactIs(condition);

        var updatedFacts = updated.Facts?.ToArray();

        // Assert
        Assert.NotSame(current, updated);
        Assert.NotEqual(current, updated);
        Assert.Null(current.Facts);
        Assert.NotNull(updatedFacts);
        Assert.Equal(new[] { new LogFact(PredefinedFacts.Conditions, condition) }, updatedFacts);
        Assert.Same(current.Logger, updated.Logger);
        Assert.Equal(current.Message, updated.Message);
        Assert.Equal(current.Level, updated.Level);
        Assert.Same(current.Exception, updated.Exception);
        Assert.Equal(current.EventId, updated.EventId);
    }

    [Fact]
    public void ShouldAppendCondition()
    {
        // Arrange
        const string existingCondition = "ready";
        const string addedCondition = "open";

        var existing = new LogFact(PredefinedFacts.Conditions, existingCondition);
        var current = CreateCurrent(facts: new LogFactCollection { existing });

        // Act
        var updated = current.AndFactIs(addedCondition);

        var updatedFacts = updated.Facts?.ToArray();

        // Assert
        Assert.NotSame(current, updated);
        Assert.NotEqual(current, updated);
        Assert.NotSame(current.Facts, updated.Facts);
        Assert.Equal(new[] { existing }, current.Facts);
        Assert.NotNull(updatedFacts);
        Assert.Equal(
            new[]
            {
                existing,
                new LogFact(PredefinedFacts.Conditions, addedCondition)
            },
            updatedFacts);
        Assert.Same(current.Logger, updated.Logger);
        Assert.Equal(current.Message, updated.Message);
        Assert.Equal(current.Level, updated.Level);
        Assert.Same(current.Exception, updated.Exception);
        Assert.Equal(current.EventId, updated.EventId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void ShouldRejectBlankCondition(string? condition)
    {
        // Arrange
        var facts = new LogFactCollection { new LogFact(PredefinedFacts.Conditions, "ready") };
        var current = CreateCurrent(facts: facts);

        // Act
        var error = Record.Exception(() => current.AndFactIs(condition!));

        // Assert
        var argumentError = Assert.IsAssignableFrom<ArgumentException>(error);
        Assert.Equal("condition", argumentError.ParamName);
        Assert.Same(facts, current.Facts);
    }

    [Fact]
    public void ShouldAddConditionFromExpression()
    {
        // Arrange
        const string existingCondition = "ready";
        const string renderedCondition = "'() => True' is True";

        Expression<Func<bool>> condition = () => true;
        var existing = new LogFact(PredefinedFacts.Conditions, existingCondition);
        var current = CreateCurrent(facts: new LogFactCollection { existing });

        // Act
        var updated = current.AndFactIs(condition);

        var updatedFacts = updated.Facts?.ToArray();

        // Assert
        Assert.NotSame(current, updated);
        Assert.NotEqual(current, updated);
        Assert.Equal(new[] { existing }, current.Facts);
        Assert.NotNull(updatedFacts);
        Assert.Equal(
            new[]
            {
                existing,
                new LogFact(PredefinedFacts.Conditions, renderedCondition)
            },
            updatedFacts);
        Assert.Same(current.Logger, updated.Logger);
        Assert.Equal(current.Message, updated.Message);
        Assert.Equal(current.Level, updated.Level);
        Assert.Same(current.Exception, updated.Exception);
        Assert.Equal(current.EventId, updated.EventId);
    }

    [Fact]
    public void ShouldRejectNullConditionExpression()
    {
        // Arrange
        var facts = new LogFactCollection { new LogFact(PredefinedFacts.Conditions, "ready") };
        var current = CreateCurrent(facts: facts);

        // Act
        var error = Record.Exception(() => current.AndFactIs((Expression<Func<bool>>)null!));

        // Assert
        var argumentError = Assert.IsType<ArgumentNullException>(error);
        Assert.Equal("condition", argumentError.ParamName);
        Assert.Same(facts, current.Facts);
    }

    [Fact]
    public void ShouldAddNamedFactWhenNoneExist()
    {
        // Arrange
        const string factName = "user";
        const string factValue = "ann";

        var current = CreateCurrent();

        // Act
        var updated = current.AndFactIs(factName, factValue);

        var updatedFacts = updated.Facts?.ToArray();

        // Assert
        Assert.NotSame(current, updated);
        Assert.NotEqual(current, updated);
        Assert.Null(current.Facts);
        Assert.NotNull(updatedFacts);
        Assert.Equal(new[] { new LogFact(factName, factValue) }, updatedFacts);
        Assert.Same(current.Logger, updated.Logger);
        Assert.Equal(current.Message, updated.Message);
        Assert.Equal(current.Level, updated.Level);
        Assert.Same(current.Exception, updated.Exception);
        Assert.Equal(current.EventId, updated.EventId);
    }

    [Fact]
    public void ShouldAppendNamedFact()
    {
        // Arrange
        const string existingName = "user";
        const string existingValue = "ann";
        const string addedName = "city";
        const string addedValue = "rome";

        var current = CreateCurrent(facts: new LogFactCollection
        {
            new LogFact(existingName, existingValue, LogLevel.Warning)
        });

        // Act
        var updated = current.AndFactIs(addedName, addedValue);

        var updatedFacts = updated.Facts?.ToArray();

        // Assert
        Assert.NotSame(current, updated);
        Assert.NotEqual(current, updated);
        Assert.NotSame(current.Facts, updated.Facts);
        Assert.Equal(new[] { new LogFact(existingName, existingValue, LogLevel.Warning) }, current.Facts);
        Assert.NotNull(updatedFacts);
        Assert.Equal(
            new[]
            {
                new LogFact(existingName, existingValue, LogLevel.Warning),
                new LogFact(addedName, addedValue)
            },
            updatedFacts);
        Assert.Same(current.Logger, updated.Logger);
        Assert.Equal(current.Message, updated.Message);
        Assert.Equal(current.Level, updated.Level);
        Assert.Same(current.Exception, updated.Exception);
        Assert.Equal(current.EventId, updated.EventId);
    }

    [Fact]
    public void ShouldRejectNullFactName()
    {
        // Arrange
        const string factValue = "ann";

        var facts = new LogFactCollection { new LogFact("user", "ann") };
        var current = CreateCurrent(facts: facts);

        // Act
        var error = Record.Exception(() => current.AndFactIs(null!, factValue));

        // Assert
        var argumentError = Assert.IsType<ArgumentNullException>(error);
        Assert.Equal("name", argumentError.ParamName);
        Assert.Same(facts, current.Facts);
    }

    [Fact]
    public void ShouldAddFactWhenConditionIsTrue()
    {
        // Arrange
        const string factName = "user";
        const string factValue = "ann";
        const bool include = true;

        var current = CreateCurrent();

        // Act
        var updated = current.AndConditionalFactIs(factName, factValue, () => include);

        var updatedFacts = updated.Facts?.ToArray();

        // Assert
        Assert.NotSame(current, updated);
        Assert.NotEqual(current, updated);
        Assert.Null(current.Facts);
        Assert.NotNull(updatedFacts);
        Assert.Equal(new[] { new LogFact(factName, factValue) }, updatedFacts);
        Assert.Same(current.Logger, updated.Logger);
        Assert.Equal(current.Message, updated.Message);
        Assert.Equal(current.Level, updated.Level);
        Assert.Same(current.Exception, updated.Exception);
        Assert.Equal(current.EventId, updated.EventId);
    }

    [Fact]
    public void ShouldKeepExpressionWhenConditionIsFalse()
    {
        // Arrange
        const string factName = "city";
        const string factValue = "rome";
        const bool include = false;

        var facts = new LogFactCollection { new LogFact("user", "ann", LogLevel.Warning) };
        var current = CreateCurrent(facts: facts);

        // Act
        var updated = current.AndConditionalFactIs(factName, factValue, () => include);

        // Assert
        Assert.Same(current, updated);
        Assert.Same(facts, updated.Facts);
        Assert.Equal(new[] { new LogFact("user", "ann", LogLevel.Warning) }, updated.Facts);
    }

    [Fact]
    public void ShouldRejectNullConditionForConditionalFact()
    {
        // Arrange
        const string factName = "user";
        const string factValue = "ann";

        var facts = new LogFactCollection { new LogFact(factName, factValue) };
        var current = CreateCurrent(facts: facts);

        // Act
        var error = Record.Exception(() => current.AndConditionalFactIs(factName, factValue, null!));

        // Assert
        var argumentError = Assert.IsType<ArgumentNullException>(error);
        Assert.Equal("condition", argumentError.ParamName);
        Assert.Same(facts, current.Facts);
    }

    [Fact]
    public void ShouldAppendDebugFact()
    {
        // Arrange
        const string existingName = "user";
        const string existingValue = "ann";
        const string debugName = "trace-id";
        const string debugValue = "dbg";

        var current = CreateCurrent(facts: new LogFactCollection
        {
            new LogFact(existingName, existingValue, LogLevel.Warning)
        });

        // Act
        var updated = current.AndDebugFactIs(debugName, debugValue);

        var updatedFacts = updated.Facts?.ToArray();

        // Assert
        Assert.NotSame(current, updated);
        Assert.NotEqual(current, updated);
        Assert.NotSame(current.Facts, updated.Facts);
        Assert.Equal(new[] { new LogFact(existingName, existingValue, LogLevel.Warning) }, current.Facts);
        Assert.NotNull(updatedFacts);
        Assert.Equal(
            new[]
            {
                new LogFact(existingName, existingValue, LogLevel.Warning),
                new LogFact(debugName, debugValue, LogLevel.Debug)
            },
            updatedFacts);
        Assert.Same(current.Logger, updated.Logger);
        Assert.Equal(current.Message, updated.Message);
        Assert.Equal(current.Level, updated.Level);
        Assert.Same(current.Exception, updated.Exception);
        Assert.Equal(current.EventId, updated.EventId);
    }

    [Fact]
    public void ShouldRejectNullNameForDebugFact()
    {
        // Arrange
        const string factValue = "dbg";

        var facts = new LogFactCollection { new LogFact("user", "ann") };
        var current = CreateCurrent(facts: facts);

        // Act
        var error = Record.Exception(() => current.AndDebugFactIs(null!, factValue));

        // Assert
        var argumentError = Assert.IsType<ArgumentNullException>(error);
        Assert.Equal("name", argumentError.ParamName);
        Assert.Same(facts, current.Facts);
    }

    [Fact]
    public void ShouldCreateLogStateFromAllProperties()
    {
        // Arrange
        const string message = "order saved";
        const string userName = "user";
        const string userValue = "ann";
        const string cityName = "city";
        const string cityValue = "rome";
        const int eventNumber = 42;
        const string eventName = "order-saved";
        const string exceptionMessage = "disk offline";

        var exception = TestTools.Capture(() => throw new InvalidOperationException(exceptionMessage));
        var description = ExceptionDescription.Create(exception);
        var eventId = new EventId(eventNumber, eventName);
        var facts = new LogFactCollection
        {
            new LogFact(userName, userValue, LogLevel.Warning),
            new LogFact(cityName, cityValue, LogLevel.Debug)
        };
        var expression = new FluentLogExpression(
            NullLogger.Instance,
            message,
            LogLevel.Error,
            description,
            eventId,
            facts);

        // Act
        var state = expression.Create();

        var stateFacts = state.Properties.Facts.ToArray();
        var userFact = stateFacts.ElementAtOrDefault(0);
        var cityFact = stateFacts.ElementAtOrDefault(1);

        // Assert
        Assert.Equal(message, state.Message);
        Assert.Same(description, state.Properties.Exception);
        Assert.Equal(exceptionMessage, state.Properties.Exception?.Message);
        Assert.Equal(exception.GetType().FullName, state.Properties.Exception?.Type);
        Assert.Equal(2, stateFacts.Length);
        Assert.Same(facts[0], userFact);
        Assert.Equal(new LogFact(userName, userValue, LogLevel.Warning), userFact);
        Assert.Same(facts[1], cityFact);
        Assert.Equal(new LogFact(cityName, cityValue, LogLevel.Debug), cityFact);
        Assert.Equal(2, facts.Count);
    }

    [Fact]
    public void ShouldWriteInitializedPropertiesToLogger()
    {
        // Arrange
        const string message = "order saved";
        const string userName = "user";
        const string userValue = "ann";
        const string cityName = "city";
        const string cityValue = "rome";
        const int eventNumber = 42;
        const string eventName = "order-saved";
        const string exceptionMessage = "disk offline";

        var exception = TestTools.Capture(() => throw new InvalidOperationException(exceptionMessage));
        var description = ExceptionDescription.Create(exception);
        var eventId = new EventId(eventNumber, eventName);
        var facts = new LogFactCollection
        {
            new LogFact(userName, userValue, LogLevel.Warning),
            new LogFact(cityName, cityValue, LogLevel.Debug)
        };
        var logger = new CapturingLogger();
        var expression = new FluentLogExpression(
            logger,
            message,
            LogLevel.Error,
            description,
            eventId,
            facts);

        // Act
        expression.Write();

        var state = logger.State;
        var stateFacts = state?.Properties.Facts.ToArray();
        var userFact = stateFacts?.ElementAtOrDefault(0);
        var cityFact = stateFacts?.ElementAtOrDefault(1);

        // Assert
        Assert.Equal(1, logger.CallCount);
        Assert.Equal(LogLevel.Error, logger.Level);
        Assert.Equal(eventId, logger.EventId);
        Assert.Null(logger.LoggedException);
        var formatter = Assert.IsAssignableFrom<Func<LogState, Exception?, string>>(logger.Formatter);
        Assert.NotNull(state);
        Assert.Equal(new LogStateFormatterSource().Func(state, null), formatter(state, null));
        Assert.Equal(message, state.Message);
        Assert.Same(description, state.Properties.Exception);
        Assert.Equal(exceptionMessage, state.Properties.Exception?.Message);
        Assert.Equal(exception.GetType().FullName, state.Properties.Exception?.Type);
        Assert.NotNull(stateFacts);
        Assert.Equal(2, stateFacts.Length);
        Assert.Same(facts[0], userFact);
        Assert.Equal(new LogFact(userName, userValue, LogLevel.Warning), userFact);
        Assert.Same(facts[1], cityFact);
        Assert.Equal(new LogFact(cityName, cityValue, LogLevel.Debug), cityFact);
        Assert.Equal(2, facts.Count);
    }

    static FluentLogExpression CreateCurrent(LogFactCollection? facts = null)
    {
        return new FluentLogExpression(
            NullLogger.Instance,
            "order saved",
            LogLevel.Error,
            ExceptionDescription.Create(new InvalidOperationException("disk offline")),
            new EventId(7, "saved"),
            facts);
    }

    sealed class CapturingLogger : ILogger
    {
        public int CallCount { get; private set; }
        public LogLevel Level { get; private set; }
        public EventId EventId { get; private set; }
        public LogState? State { get; private set; }
        public Exception? LoggedException { get; private set; }
        public Delegate? Formatter { get; private set; }

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            CallCount++;
            Level = logLevel;
            EventId = eventId;
            State = state as LogState;
            LoggedException = exception;
            Formatter = formatter;
        }
    }
}
