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
        var fact = LogFactValue.CreateSimple(value);

        // Assert
        Assert.False(fact.IsArray);
        Assert.Equal(value, fact.Value);
    }

    [Fact]
    public void ShouldStoreNullScalar()
    {
        // Arrange

        // Act
        var fact = LogFactValue.CreateSimple(null!);

        // Assert
        Assert.False(fact.IsArray);
        Assert.Null(fact.Value);
    }

    [Fact]
    public void ShouldThrowWhenInitialValueIsNull()
    {
        // Arrange
        const string additionValue = "bob";

        var addition = LogFactValue.CreateSimple(additionValue);

        // Act
        var error = Record.Exception(() => LogFactValue.CreateArray(null!, addition));

        // Assert
        var argumentError = Assert.IsType<ArgumentNullException>(error);
        Assert.Equal("initial", argumentError.ParamName);
    }

    [Fact]
    public void ShouldThrowWhenAdditionValueIsNull()
    {
        // Arrange
        const string initialValue = "ann";

        var initial = LogFactValue.CreateSimple(initialValue);

        // Act
        var error = Record.Exception(() => LogFactValue.CreateArray(initial, null!));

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

        var initial = LogFactValue.CreateSimple(first);
        var addition = LogFactValue.CreateSimple(second);

        // Act
        var fact = LogFactValue.CreateArray(initial, addition);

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

        var initial = LogFactValue.CreateSimple(first);
        var addition = LogFactValue.CreateSimple(null!);

        // Act
        var fact = LogFactValue.CreateArray(initial, addition);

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

        var array = LogFactValue.CreateArray(
            LogFactValue.CreateSimple(first),
            LogFactValue.CreateSimple(second));
        var addition = LogFactValue.CreateSimple(third);

        // Act
        var fact = LogFactValue.CreateArray(array, addition);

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

        var initial = LogFactValue.CreateSimple(first);
        var array = LogFactValue.CreateArray(
            LogFactValue.CreateSimple(second),
            LogFactValue.CreateSimple(third));

        // Act
        var fact = LogFactValue.CreateArray(initial, array);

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

        var initial = LogFactValue.CreateArray(
            LogFactValue.CreateSimple(first),
            LogFactValue.CreateSimple(second));
        var addition = LogFactValue.CreateArray(
            LogFactValue.CreateSimple(third),
            LogFactValue.CreateSimple(fourth));

        // Act
        var fact = LogFactValue.CreateArray(initial, addition);

        var values = fact.ToArray();

        // Assert
        Assert.True(fact.IsArray);
        Assert.Equal(new object[] { first, second, third, fourth }, values);
    }
}
