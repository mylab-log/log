using MyLab.Log.Core;

namespace UnitTests.Core;

public class LogFactsBehavior
{
    [Fact]
    public void ShouldBeEmptyWhenCreated()
    {
        // Arrange

        // Act
        var facts = new LogFacts();

        // Assert
        Assert.Empty(facts);
        Assert.Equal(0, facts.Count);
    }

    [Fact]
    public void ShouldStoreAddedFact()
    {
        // Arrange
        const string name = "user";
        const string value = "ann";

        var facts = new LogFacts();

        // Act
        facts.AddFact(name, LogFactValue.CreateSimple(value));

        var fact = facts[name];

        // Assert
        Assert.Single(facts);
        Assert.False(fact.IsArray);
        Assert.Equal(value, fact.Value);
    }

    [Fact]
    public void ShouldAssignFactByName()
    {
        // Arrange
        const string name = "user";
        const string value = "ann";

        var facts = new LogFacts();
        var fact = LogFactValue.CreateSimple(value);

        // Act
        facts[name] = fact;

        // Assert
        Assert.Single(facts);
        Assert.Same(fact, facts[name]);
    }

    [Fact]
    public void ShouldReplaceAssignedFact()
    {
        // Arrange
        const string name = "user";
        const string first = "ann";
        const string second = "bob";

        var facts = new LogFacts();
        facts[name] = LogFactValue.CreateSimple(first);
        var replacement = LogFactValue.CreateSimple(second);

        // Act
        facts[name] = replacement;

        var fact = facts[name];

        // Assert
        Assert.Single(facts);
        Assert.Same(replacement, fact);
        Assert.False(fact.IsArray);
        Assert.Equal(second, fact.Value);
    }

    [Fact]
    public void ShouldThrowWhenFactNameIsUnknown()
    {
        // Arrange
        const string factName = "missing";

        var facts = new LogFacts();

        // Act
        var error = Record.Exception(() => facts[factName]);

        // Assert
        Assert.IsType<KeyNotFoundException>(error);
    }

    [Fact]
    public void ShouldCopyPairsFromOrigin()
    {
        // Arrange
        const string name = "user";
        const string value = "ann";

        var origin = new Dictionary<string, LogFactValue>
        {
            [name] = LogFactValue.CreateSimple(value)
        };

        // Act
        var facts = new LogFacts(origin);

        var fact = facts[name];

        // Assert
        Assert.Single(facts);
        Assert.False(fact.IsArray);
        Assert.Equal(value, fact.Value);
    }

    [Fact]
    public void ShouldKeepCopiedPairsWhenOriginChanges()
    {
        // Arrange
        const string name = "user";
        const string original = "ann";
        const string replacement = "bob";

        var origin = new Dictionary<string, LogFactValue>
        {
            [name] = LogFactValue.CreateSimple(original)
        };
        var facts = new LogFacts(origin);

        // Act
        origin[name] = LogFactValue.CreateSimple(replacement);

        // Assert
        Assert.Equal(original, facts[name].Value);
    }

    [Fact]
    public void ShouldCollectValuesWhenFactNameAlreadyExists()
    {
        // Arrange
        const string name = "user";
        const string first = "ann";
        const string second = "bob";

        var facts = new LogFacts();
        facts.AddFact(name, LogFactValue.CreateSimple(first));

        // Act
        facts.AddFact(name, LogFactValue.CreateSimple(second));

        var fact = facts[name];
        var values = fact.ToArray();

        // Assert
        Assert.Single(facts);
        Assert.True(fact.IsArray);
        Assert.Equal(new object[] { first, second }, values);
    }

    [Fact]
    public void ShouldAppendNextValueWhenFactIsAlreadyArray()
    {
        // Arrange
        const string name = "user";
        const string first = "ann";
        const string second = "bob";
        const string third = "cia";

        var facts = new LogFacts();
        facts.AddFact(name, LogFactValue.CreateSimple(first));
        facts.AddFact(name, LogFactValue.CreateSimple(second));

        // Act
        facts.AddFact(name, LogFactValue.CreateSimple(third));

        var values = facts[name].ToArray();

        // Assert
        Assert.Single(facts);
        Assert.True(facts[name].IsArray);
        Assert.Equal(new object[] { first, second, third }, values);
    }

    [Fact]
    public void ShouldEnumerateFactsInInsertionOrder()
    {
        // Arrange
        const string firstName = "user";
        const string firstValue = "ann";
        const string secondName = "city";
        const string secondValue = "rome";

        var facts = new LogFacts();
        facts.AddFact(firstName, LogFactValue.CreateSimple(firstValue));
        facts.AddFact(secondName, LogFactValue.CreateSimple(secondValue));

        // Act
        var pairs = facts.ToArray();

        // Assert
        Assert.Equal(2, pairs.Length);
        Assert.Equal(firstName, pairs[0].Key);
        Assert.Equal(firstValue, pairs[0].Value.Value);
        Assert.Equal(secondName, pairs[1].Key);
        Assert.Equal(secondValue, pairs[1].Value.Value);
    }
}
