using MyLab.Log.Core;
using MyLab.Log.Serializing;
using MyLab.Log.Serializing.SeparatedString;

namespace UnitTests.Serializing.SeparatedString;

public class SeparatedStringFactsSrializerBehavior
{
    [Theory]
    [MemberData(nameof(ScalarTypes))]
    public void ShouldClassifyScalarType(Type? type, bool supported)
    {
        // Arrange

        // Act
        var actual = SeparatedStringFactsSerializer.IsSupportedType(type);

        // Assert
        Assert.Equal(supported, actual);
    }

    [Fact]
    public void ShouldReturnEmptyStringWhenFactsAreEmpty()
    {
        // Arrange
        var facts = new LogFactCollection();

        // Act
        var actual = new SeparatedStringFactsSerializer(Colorizing.Disabled).Serialize(facts);

        // Assert
        Assert.Equal(string.Empty, actual);
    }

    [Fact]
    public void ShouldJoinFactsWithCommaAndSpace()
    {
        // Arrange
        const int count = 7;
        const string name = "ann";

        var facts = new LogFactCollection
        {
            new LogFact("count", count),
            new LogFact("name", name)
        };
        var expected = "count=" + count + ", name=\"" + name + "\"";

        // Act
        var actual = new SeparatedStringFactsSerializer(Colorizing.Disabled).Serialize(facts);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void ShouldFormatIntegerFact()
    {
        // Arrange
        const int count = 7;

        var facts = new LogFactCollection
        {
            new LogFact("count", count)
        };
        var expected = "count=" + count;

        // Act
        var actual = new SeparatedStringFactsSerializer(Colorizing.Disabled).Serialize(facts);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void ShouldFormatBooleanFact()
    {
        // Arrange
        const bool enabled = true;

        var facts = new LogFactCollection
        {
            new LogFact("enabled", enabled)
        };
        var expected = "enabled=" + enabled;

        // Act
        var actual = new SeparatedStringFactsSerializer(Colorizing.Disabled).Serialize(facts);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void ShouldQuoteStringFact()
    {
        // Arrange
        const string name = "ann";

        var facts = new LogFactCollection
        {
            new LogFact("name", name)
        };
        var expected = "name=\"" + name + "\"";

        // Act
        var actual = new SeparatedStringFactsSerializer(Colorizing.Disabled).Serialize(facts);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void ShouldFormatGuidFactWithoutHyphens()
    {
        // Arrange
        const string idText = "00112233-4455-6677-8899-aabbccddeeff";

        var id = Guid.Parse(idText);
        var facts = new LogFactCollection
        {
            new LogFact("id", id)
        };
        var expected = "id=" + id.ToString(Formats.Guid);

        // Act
        var actual = new SeparatedStringFactsSerializer(Colorizing.Disabled).Serialize(facts);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void ShouldFormatDateTimeFact()
    {
        // Arrange
        var moment = new DateTime(2024, 5, 6, 7, 8, 9, 10, DateTimeKind.Utc);

        var facts = new LogFactCollection
        {
            new LogFact("moment", moment)
        };
        var expected = "moment=" + moment.ToString(Formats.DateTime);

        // Act
        var actual = new SeparatedStringFactsSerializer(Colorizing.Disabled).Serialize(facts);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void ShouldFormatDateTimeOffsetFact()
    {
        // Arrange
        var moment = new DateTimeOffset(2024, 5, 6, 7, 8, 9, 10, TimeSpan.FromHours(3));

        var facts = new LogFactCollection
        {
            new LogFact("offset", moment)
        };
        var expected = "offset=" + moment.ToString(Formats.DateTime);

        // Act
        var actual = new SeparatedStringFactsSerializer(Colorizing.Disabled).Serialize(facts);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void ShouldFormatTimeSpanFact()
    {
        // Arrange
        var duration = new TimeSpan(1, 2, 3, 4, 5);

        var facts = new LogFactCollection
        {
            new LogFact("duration", duration)
        };
        var expected = "duration=" + duration.ToString(Formats.TimeSpan);

        // Act
        var actual = new SeparatedStringFactsSerializer(Colorizing.Disabled).Serialize(facts);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void ShouldWriteNullFactAsNull()
    {
        // Arrange
        var facts = new LogFactCollection
        {
            new LogFact("empty", null)
        };

        // Act
        var actual = new SeparatedStringFactsSerializer(Colorizing.Disabled).Serialize(facts);

        // Assert
        Assert.Equal("empty=null", actual);
    }

    [Fact]
    public void ShouldWriteUnsupportedFactAsUnsupported()
    {
        // Arrange
        var facts = new LogFactCollection
        {
            new LogFact("extra", new object())
        };

        // Act
        var actual = new SeparatedStringFactsSerializer(Colorizing.Disabled).Serialize(facts);

        // Assert
        Assert.Equal("extra=unsupported", actual);
    }

    public static IEnumerable<object?[]> ScalarTypes()
    {
        yield return [null, true];
        yield return [typeof(int), true];
        yield return [typeof(bool), true];
        yield return [typeof(double), true];
        yield return [typeof(char), true];
        yield return [typeof(string), true];
        yield return [typeof(Guid), true];
        yield return [typeof(DateTime), true];
        yield return [typeof(DateTimeOffset), true];
        yield return [typeof(TimeSpan), true];
        yield return [typeof(decimal), false];
        yield return [typeof(object), false];
        yield return [typeof(Exception), false];
    }
}
