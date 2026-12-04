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
        data.AddFact(factName, factValue);

        var facts = data.GetFacts();

        // Assert
        Assert.NotNull(facts);
        Assert.Equal(factValue, facts[factName]);
    }

    [Fact]
    public void ShouldReplaceFactWithTheSameName()
    {
        // Arrange
        const string message = "boom";
        const string factName = "user";
        const string firstValue = "ann";
        const string secondValue = "bob";

        var data = new ExceptionLogData(new InvalidOperationException(message));
        data.AddFact(factName, firstValue);

        // Act
        data.AddFact(factName, secondValue);

        var facts = data.GetFacts();

        // Assert
        Assert.NotNull(facts);
        Assert.Single(facts);
        Assert.Equal(secondValue, facts[factName]);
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
        data.AddFact(factName, factValue);
        data.AddFact(attemptName, attempt);

        var facts = new ExceptionLogData(exception).GetFacts();

        // Assert
        Assert.NotNull(facts);
        Assert.Equal(factValue, facts[factName]);
        Assert.Equal(attempt, facts[attemptName]);
    }
}
