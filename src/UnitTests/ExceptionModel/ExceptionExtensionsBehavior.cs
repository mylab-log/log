using System.Linq.Expressions;
using Microsoft.Extensions.Logging;
using Moq;
using MyLab.Log.Core;
using MyLab.Log.ExceptionModel;
using MyLab.Log.Fluent;

namespace UnitTests.ExceptionModel;

public class ExceptionExtensionsBehavior
{
    [Fact]
    public void ShouldStoreCondition()
    {
        // Arrange
        const string message = "boom";
        const string condition = "ready";

        var exception = new InvalidOperationException(message);

        // Act
        var returned = exception.AndFactIs(condition);

        var facts = new ExceptionLogData(exception).GetFacts();
        var fact = facts?.SingleOrDefault();

        // Assert
        Assert.Same(exception, returned);
        Assert.NotNull(fact);
        Assert.Equal(new LogFact(PredefinedFacts.Conditions, condition), fact);
    }

    [Fact]
    public void ShouldAppendCondition()
    {
        // Arrange
        const string message = "boom";
        const string existingCondition = "ready";
        const string addedCondition = "open";

        var exception = new InvalidOperationException(message);
        exception.AndFactIs(existingCondition);

        // Act
        exception.AndFactIs(addedCondition);

        var facts = new ExceptionLogData(exception).GetFacts()?.ToArray();

        // Assert
        Assert.NotNull(facts);
        Assert.Equal(
            new[]
            {
                new LogFact(PredefinedFacts.Conditions, existingCondition),
                new LogFact(PredefinedFacts.Conditions, addedCondition)
            },
            facts);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void ShouldRejectBlankCondition(string? condition)
    {
        // Arrange
        const string message = "boom";

        var exception = new InvalidOperationException(message);

        // Act
        var error = Record.Exception(() => exception.AndFactIs(condition!));

        var facts = new ExceptionLogData(exception).GetFacts();

        // Assert
        var argumentError = Assert.IsAssignableFrom<ArgumentException>(error);
        Assert.Equal("condition", argumentError.ParamName);
        Assert.Null(facts);
    }

    [Fact]
    public void ShouldStoreConditionFromExpression()
    {
        // Arrange
        const string message = "boom";
        const string renderedCondition = "'() => True' is True";

        Expression<Func<bool>> condition = () => true;
        var exception = new InvalidOperationException(message);

        // Act
        var returned = exception.AndFactIs(condition);

        var facts = new ExceptionLogData(exception).GetFacts();
        var fact = facts?.SingleOrDefault();

        // Assert
        Assert.Same(exception, returned);
        Assert.NotNull(fact);
        Assert.Equal(new LogFact(PredefinedFacts.Conditions, renderedCondition), fact);
    }

    [Fact]
    public void ShouldRejectNullConditionExpression()
    {
        // Arrange
        const string message = "boom";

        var exception = new InvalidOperationException(message);

        // Act
        var error = Record.Exception(() => exception.AndFactIs((Expression<Func<bool>>)null!));

        var facts = new ExceptionLogData(exception).GetFacts();

        // Assert
        var argumentError = Assert.IsType<ArgumentNullException>(error);
        Assert.Equal("condition", argumentError.ParamName);
        Assert.Null(facts);
    }

    [Fact]
    public void ShouldStoreNamedFact()
    {
        // Arrange
        const string message = "boom";
        const string factName = "user";
        const string factValue = "ann";

        var exception = new InvalidOperationException(message);

        // Act
        var returned = exception.AndFactIs(factName, factValue);

        var facts = new ExceptionLogData(exception).GetFacts();
        var fact = facts?.SingleOrDefault();

        // Assert
        Assert.Same(exception, returned);
        Assert.NotNull(fact);
        Assert.Equal(new LogFact(factName, factValue), fact);
    }

    [Fact]
    public void ShouldAppendNamedFact()
    {
        // Arrange
        const string message = "boom";
        const string existingName = "user";
        const string existingValue = "ann";
        const string addedName = "city";
        const string addedValue = "rome";

        var exception = new InvalidOperationException(message);
        exception.AndFactIs(existingName, existingValue);

        // Act
        exception.AndFactIs(addedName, addedValue);

        var facts = new ExceptionLogData(exception).GetFacts()?.ToArray();

        // Assert
        Assert.NotNull(facts);
        Assert.Equal(
            new[]
            {
                new LogFact(existingName, existingValue),
                new LogFact(addedName, addedValue)
            },
            facts);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void ShouldRejectBlankFactName(string? name)
    {
        // Arrange
        const string message = "boom";
        const string factValue = "ann";

        var exception = new InvalidOperationException(message);

        // Act
        var error = Record.Exception(() => exception.AndFactIs(name!, factValue));

        var facts = new ExceptionLogData(exception).GetFacts();

        // Assert
        var argumentError = Assert.IsAssignableFrom<ArgumentException>(error);
        Assert.Equal("name", argumentError.ParamName);
        Assert.Null(facts);
    }

    [Fact]
    public void ShouldThrowWhenExceptionIsNull()
    {
        // Arrange
        const string factName = "user";
        const string factValue = "ann";

        Exception? exception = null;

        // Act
        var error = Record.Exception(() => exception!.AndFactIs(factName, factValue));

        // Assert
        var argumentError = Assert.IsType<ArgumentNullException>(error);
        Assert.Equal("e", argumentError.ParamName);
    }

    [Fact]
    public void ShouldStoreFactWhenConditionIsTrue()
    {
        // Arrange
        const string message = "boom";
        const string factName = "user";
        const string factValue = "ann";
        const bool include = true;

        var exception = new InvalidOperationException(message);

        // Act
        var returned = exception.AndConditionalFactIs(factName, factValue, () => include);

        var facts = new ExceptionLogData(exception).GetFacts();
        var fact = facts?.SingleOrDefault();

        // Assert
        Assert.Same(exception, returned);
        Assert.NotNull(fact);
        Assert.Equal(new LogFact(factName, factValue), fact);
    }

    [Fact]
    public void ShouldLeaveExceptionUnchangedWhenConditionIsFalse()
    {
        // Arrange
        const string message = "boom";
        const string existingName = "user";
        const string existingValue = "ann";
        const string skippedName = "city";
        const string skippedValue = "rome";
        const bool include = false;

        var exception = new InvalidOperationException(message);
        exception.AndFactIs(existingName, existingValue);

        // Act
        var returned = exception.AndConditionalFactIs(skippedName, skippedValue, () => include);

        var facts = new ExceptionLogData(exception).GetFacts()?.ToArray();

        // Assert
        Assert.Same(exception, returned);
        Assert.NotNull(facts);
        Assert.Equal(new[] { new LogFact(existingName, existingValue) }, facts);
    }

    [Fact]
    public void ShouldRejectNullConditionForConditionalFact()
    {
        // Arrange
        const string message = "boom";
        const string factName = "user";
        const string factValue = "ann";

        var exception = new InvalidOperationException(message);

        // Act
        var error = Record.Exception(() => exception.AndConditionalFactIs(factName, factValue, null!));

        var facts = new ExceptionLogData(exception).GetFacts();

        // Assert
        var argumentError = Assert.IsType<ArgumentNullException>(error);
        Assert.Equal("condition", argumentError.ParamName);
        Assert.Null(facts);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void ShouldRejectBlankNameWhenConditionIsTrue(string? name)
    {
        // Arrange
        const string message = "boom";
        const string factValue = "ann";
        const bool include = true;

        var exception = new InvalidOperationException(message);

        // Act
        var error = Record.Exception(() => exception.AndConditionalFactIs(name!, factValue, () => include));

        var facts = new ExceptionLogData(exception).GetFacts();

        // Assert
        var argumentError = Assert.IsAssignableFrom<ArgumentException>(error);
        Assert.Equal("name", argumentError.ParamName);
        Assert.Null(facts);
    }

    [Fact]
    public void ShouldStoreDebugFact()
    {
        // Arrange
        const string message = "boom";
        const string factName = "trace-id";
        const string factValue = "dbg";

        var exception = new InvalidOperationException(message);

        // Act
        var returned = exception.AndDebugFactIs(factName, factValue);

        var facts = new ExceptionLogData(exception).GetFacts();
        var fact = facts?.SingleOrDefault();

        // Assert
        Assert.Same(exception, returned);
        Assert.NotNull(fact);
        Assert.Equal(new LogFact(factName, factValue, LogLevel.Debug), fact);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void ShouldRejectBlankNameForDebugFact(string? name)
    {
        // Arrange
        const string message = "boom";
        const string factValue = "dbg";

        var exception = new InvalidOperationException(message);

        // Act
        var error = Record.Exception(() => exception.AndDebugFactIs(name!, factValue));

        var facts = new ExceptionLogData(exception).GetFacts();

        // Assert
        var argumentError = Assert.IsAssignableFrom<ArgumentException>(error);
        Assert.Equal("name", argumentError.ParamName);
        Assert.Null(facts);
    }

    [Fact]
    public void ShouldCopyFactsFromCurrentScope()
    {
        // Arrange
        const string message = "boom";
        const string userName = "user";
        const string userValue = "ann";
        const string cityName = "city";
        const string cityValue = "rome";

        var scope = new LogFactCollection
        {
            new LogFact(userName, userValue, LogLevel.Warning),
            new LogFact(cityName, cityValue, LogLevel.Debug)
        };
        var fluent = new Mock<IFluentLogger>();
        fluent.Setup(logger => logger.GetCurrentScope()).Returns(scope);
        var exception = new InvalidOperationException(message);

        // Act
        var returned = exception.AndScopedFacts(fluent.Object);

        var facts = new ExceptionLogData(exception).GetFacts()?.ToArray();

        // Assert
        Assert.Same(exception, returned);
        Assert.NotNull(facts);
        Assert.Equal(
            new[]
            {
                new LogFact(userName, userValue, LogLevel.Warning),
                new LogFact(cityName, cityValue, LogLevel.Debug)
            },
            facts);
    }
}
