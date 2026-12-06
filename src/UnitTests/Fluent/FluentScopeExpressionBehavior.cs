using System.Linq.Expressions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using MyLab.Log.Core;
using MyLab.Log.Fluent;

namespace UnitTests.Fluent;

public class FluentScopeExpressionBehavior
{
    [Fact]
    public void ShouldAddConditionWhenNoneExist()
    {
        // Arrange
        const string condition = "ready";

        var current = new FluentScopeExpression(NullLogger.Instance);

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
    }

    [Fact]
    public void ShouldAppendCondition()
    {
        // Arrange
        const string existingName = "user";
        const string existingValue = "ann";
        const string condition = "ready";

        var existing = new LogFact(existingName, existingValue, LogLevel.Warning);
        var current = new FluentScopeExpression(
            NullLogger.Instance,
            [existing]);

        // Act
        var updated = current.AndFactIs(condition);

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
                new LogFact(PredefinedFacts.Conditions, condition)
            },
            updatedFacts);
        Assert.Same(current.Logger, updated.Logger);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void ShouldRejectBlankCondition(string? condition)
    {
        // Arrange
        var facts = new LogFactCollection { new LogFact("user", "ann") };
        var current = new FluentScopeExpression(NullLogger.Instance, facts);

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
        const string renderedCondition = "'() => True' is True";

        Expression<Func<bool>> condition = () => true;
        var current = new FluentScopeExpression(NullLogger.Instance);

        // Act
        var updated = current.AndFactIs(condition);

        var updatedFacts = updated.Facts?.ToArray();

        // Assert
        Assert.NotSame(current, updated);
        Assert.NotEqual(current, updated);
        Assert.Null(current.Facts);
        Assert.NotNull(updatedFacts);
        Assert.Equal(new[] { new LogFact(PredefinedFacts.Conditions, renderedCondition) }, updatedFacts);
        Assert.Same(current.Logger, updated.Logger);
    }

    [Fact]
    public void ShouldRejectNullConditionExpression()
    {
        // Arrange
        var facts = new LogFactCollection { new LogFact("user", "ann") };
        var current = new FluentScopeExpression(NullLogger.Instance, facts);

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

        var current = new FluentScopeExpression(NullLogger.Instance);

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
    }

    [Fact]
    public void ShouldAppendNamedFact()
    {
        // Arrange
        const string existingName = "user";
        const string existingValue = "ann";
        const string addedName = "city";
        const string addedValue = "rome";

        var existing = new LogFact(existingName, existingValue, LogLevel.Warning);
        var current = new FluentScopeExpression(
            NullLogger.Instance,
            new LogFactCollection { existing });

        // Act
        var updated = current.AndFactIs(addedName, addedValue);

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
                new LogFact(addedName, addedValue)
            },
            updatedFacts);
        Assert.Same(current.Logger, updated.Logger);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void ShouldRejectBlankFactName(string? name)
    {
        // Arrange
        const string factValue = "ann";

        var facts = new LogFactCollection { new LogFact("user", "ann") };
        var current = new FluentScopeExpression(NullLogger.Instance, facts);

        // Act
        var error = Record.Exception(() => current.AndFactIs(name!, factValue));

        // Assert
        var argumentError = Assert.IsAssignableFrom<ArgumentException>(error);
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

        var current = new FluentScopeExpression(NullLogger.Instance);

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
    }

    [Fact]
    public void ShouldKeepExpressionWhenConditionIsFalse()
    {
        // Arrange
        const string factName = "city";
        const string factValue = "rome";
        const bool include = false;

        var facts = new LogFactCollection { new LogFact("user", "ann", LogLevel.Warning) };
        var current = new FluentScopeExpression(NullLogger.Instance, facts);

        // Act
        var updated = current.AndConditionalFactIs(factName, factValue, () => include);

        // Assert
        Assert.Same(current, updated);
        Assert.Same(facts, updated.Facts);
        Assert.Equal(new[] { new LogFact("user", "ann", LogLevel.Warning) }, facts);
    }

    [Fact]
    public void ShouldRejectNullConditionForConditionalFact()
    {
        // Arrange
        const string factName = "user";
        const string factValue = "ann";

        var facts = new LogFactCollection { new LogFact(factName, factValue) };
        var current = new FluentScopeExpression(NullLogger.Instance, facts);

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

        var existing = new LogFact(existingName, existingValue, LogLevel.Warning);
        var current = new FluentScopeExpression(
            NullLogger.Instance,
            new LogFactCollection { existing });

        // Act
        var updated = current.AndDebugFactIs(debugName, debugValue);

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
                new LogFact(debugName, debugValue, LogLevel.Debug)
            },
            updatedFacts);
        Assert.Same(current.Logger, updated.Logger);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void ShouldRejectBlankNameForDebugFact(string? name)
    {
        // Arrange
        const string factValue = "dbg";

        var facts = new LogFactCollection { new LogFact("user", "ann") };
        var current = new FluentScopeExpression(NullLogger.Instance, facts);

        // Act
        var error = Record.Exception(() => current.AndDebugFactIs(name!, factValue));

        // Assert
        var argumentError = Assert.IsAssignableFrom<ArgumentException>(error);
        Assert.Equal("name", argumentError.ParamName);
        Assert.Same(facts, current.Facts);
    }

    [Fact]
    public void ShouldPassFactsToLogger()
    {
        // Arrange
        const string factName = "user";
        const string factValue = "ann";

        var facts = new LogFactCollection { new LogFact(factName, factValue) };
        var logger = new ScopeCapturingLogger();
        var expression = new FluentScopeExpression(logger, facts);

        // Act
        var handle = expression.Begin();

        // Assert
        Assert.Same(logger.ScopeHandle, handle);
        Assert.Same(facts, logger.BegunScope);
    }

    [Fact]
    public void ShouldPassEmptyCollectionWhenNoFactsWereAdded()
    {
        // Arrange
        var logger = new ScopeCapturingLogger();
        var expression = new FluentScopeExpression(logger);

        // Act
        var handle = expression.Begin();

        var scope = logger.BegunScope as LogFactCollection;

        // Assert
        Assert.Same(logger.ScopeHandle, handle);
        Assert.NotNull(scope);
        Assert.Empty(scope);
    }

    sealed class ScopeCapturingLogger : ILogger
    {
        public object? BegunScope { get; private set; }
        public IDisposable ScopeHandle { get; } = new ScopeDisposal();

        public IDisposable BeginScope<TState>(TState state) where TState : notnull
        {
            BegunScope = state;
            return ScopeHandle;
        }

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
        }

        sealed class ScopeDisposal : IDisposable
        {
            public void Dispose()
            {
            }
        }
    }
}
