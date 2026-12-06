using Microsoft.Extensions.Logging;
using MyLab.Log.Core;
using MyLab.Log.ExceptionModel;

namespace UnitTests.ExceptionModel;

public class ExceptionLogDataBehavior
{
    [Fact]
    public void ShouldThrowWhenExceptionIsNull()
    {
        // Arrange

        // Act
        var error = Record.Exception(() => new ExceptionLogData(null!));

        // Assert
        var argumentError = Assert.IsType<ArgumentNullException>(error);
        Assert.Equal("e", argumentError.ParamName);
    }

    [Fact]
    public void ShouldReturnNullWhenFactsWereNotAdded()
    {
        // Arrange
        const string message = "boom";

        var data = new ExceptionLogData(new InvalidOperationException(message));

        // Act
        var facts = data.GetFacts();

        // Assert
        Assert.Null(facts);
    }

    [Fact]
    public void ShouldStoreAddedFact()
    {
        // Arrange
        const string message = "boom";
        const string factName = "user";
        const string factValue = "ann";

        var data = new ExceptionLogData(new InvalidOperationException(message));

        // Act
        data.AddFact(new LogFact(factName, factValue));

        var facts = data.GetFacts();

        // Assert
        Assert.NotNull(facts);
        Assert.Equal(factValue, facts.SingleByName(factName).Value);
    }

    [Fact]
    public void ShouldKeepBothFactsWhenNameAlreadyExists()
    {
        // Arrange
        const string message = "boom";
        const string factName = "user";
        const string firstValue = "ann";
        const string secondValue = "bob";

        var data = new ExceptionLogData(new InvalidOperationException(message));
        data.AddFact(new LogFact(factName, firstValue));

        // Act
        data.AddFact(new LogFact(factName, secondValue));

        var facts = data.GetFacts();
        var values = facts?.WhereWithNameOrDefault(factName).Select(fact => fact.Value).ToArray();

        // Assert
        Assert.NotNull(facts);
        Assert.Equal(2, facts.Count);
        Assert.Equal(new object?[] { firstValue, secondValue }, values);
    }

    [Fact]
    public void ShouldKeepFactsOnTheException()
    {
        // Arrange
        const string message = "boom";
        const string factName = "user";
        const string factValue = "ann";
        const int attempt = 2;
        const string attemptName = "attempt";

        var exception = new InvalidOperationException(message);
        var data = new ExceptionLogData(exception);

        // Act
        data.AddFact(new LogFact(factName, factValue));
        data.AddFact(new LogFact(attemptName, attempt));

        var facts = new ExceptionLogData(exception).GetFacts();

        // Assert
        Assert.NotNull(facts);
        Assert.Equal(factValue, facts.SingleByName(factName).Value);
        Assert.Equal(attempt, facts.SingleByName(attemptName).Value);
    }

    [Fact]
    public void ShouldStoreAddedFactRange()
    {
        // Arrange
        const string message = "boom";
        const string userName = "user";
        const string userValue = "ann";
        const string cityName = "city";
        const string cityValue = "rome";

        var user = new LogFact(userName, userValue, LogLevel.Warning);
        var city = new LogFact(cityName, cityValue, LogLevel.Debug);
        var exception = new InvalidOperationException(message);
        var data = new ExceptionLogData(exception);

        // Act
        data.AddFactRange(new[] { user, city });

        var facts = new ExceptionLogData(exception).GetFacts()?.ToArray();

        // Assert
        Assert.NotNull(facts);
        Assert.Equal(new[] { user, city }, facts);
    }
}
