using MyLab.Log.Core;

namespace UnitTests.Core;

public class LogFactValueBehavior
{
    [Fact]
    public void ShouldStoreScalarWithoutMarkingItAsArray()
    {
        // Arrange
        const string value = "ann";

        // Act
        var fact = LogFact.CreateSimple(value);

        // Assert
        Assert.False(fact.IsArray);
        Assert.Equal(value, fact.Value);
    }

    [Fact]
    public void ShouldStoreNullScalar()
    {
        // Arrange

        // Act
        var fact = LogFact.CreateSimple(null!);

        // Assert
        Assert.False(fact.IsArray);
        Assert.Null(fact.Value);
    }

    [Fact]
    public void ShouldThrowWhenInitialValueIsNull()
    {
        // Arrange
        const string additionValue = "bob";

        var addition = LogFact.CreateSimple(additionValue);

        // Act
        var error = Record.Exception(() => LogFact.CreateArray(null!, addition));

        // Assert
        var argumentError = Assert.IsType<ArgumentNullException>(error);
        Assert.Equal("initial", argumentError.ParamName);
    }

    [Fact]
    public void ShouldThrowWhenAdditionValueIsNull()
    {
        // Arrange
        const string initialValue = "ann";

        var initial = LogFact.CreateSimple(initialValue);

        // Act
        var error = Record.Exception(() => LogFact.CreateArray(initial, null!));

        // Assert
        var argumentError = Assert.IsType<ArgumentNullException>(error);
        Assert.Equal("addition", argumentError.ParamName);
    }

    [Fact]
    public void ShouldCombineTwoScalarsIntoArray()
    {
        // Arrange
        const string first = "ann";
        const string second = "bob";

        var initial = LogFact.CreateSimple(first);
        var addition = LogFact.CreateSimple(second);

        // Act
        var fact = LogFact.CreateArray(initial, addition);

        var values = fact.ToArray();

        // Assert
        Assert.True(fact.IsArray);
        Assert.Equal(new object[] { first, second }, values);
    }

    [Fact]
    public void ShouldKeepNullWhenCombiningScalars()
    {
        // Arrange
        const string first = "ann";

        var initial = LogFact.CreateSimple(first);
        var addition = LogFact.CreateSimple(null!);

        // Act
        var fact = LogFact.CreateArray(initial, addition);

        var values = fact.ToArray();

        // Assert
        Assert.True(fact.IsArray);
        Assert.Equal(new object?[] { first, null }, values);
    }

    [Fact]
    public void ShouldAppendScalarToArray()
    {
        // Arrange
        const string first = "ann";
        const string second = "bob";
        const string third = "cia";

        var array = LogFact.CreateArray(
            LogFact.CreateSimple(first),
            LogFact.CreateSimple(second));
        var addition = LogFact.CreateSimple(third);

        // Act
        var fact = LogFact.CreateArray(array, addition);

        var values = fact.ToArray();

        // Assert
        Assert.True(fact.IsArray);
        Assert.Equal(new object[] { first, second, third }, values);
    }

    [Fact]
    public void ShouldPlaceScalarBeforeExistingArray()
    {
        // Arrange
        const string first = "ann";
        const string second = "bob";
        const string third = "cia";

        var initial = LogFact.CreateSimple(first);
        var array = LogFact.CreateArray(
            LogFact.CreateSimple(second),
            LogFact.CreateSimple(third));

        // Act
        var fact = LogFact.CreateArray(initial, array);

        var values = fact.ToArray();

        // Assert
        Assert.True(fact.IsArray);
        Assert.Equal(new object[] { first, second, third }, values);
    }

    [Fact]
    public void ShouldCombineTwoArraysInOrder()
    {
        // Arrange
        const string first = "ann";
        const string second = "bob";
        const string third = "cia";
        const string fourth = "dan";

        var initial = LogFact.CreateArray(
            LogFact.CreateSimple(first),
            LogFact.CreateSimple(second));
        var addition = LogFact.CreateArray(
            LogFact.CreateSimple(third),
            LogFact.CreateSimple(fourth));

        // Act
        var fact = LogFact.CreateArray(initial, addition);

        var values = fact.ToArray();

        // Assert
        Assert.True(fact.IsArray);
        Assert.Equal(new object[] { first, second, third, fourth }, values);
    }
}
