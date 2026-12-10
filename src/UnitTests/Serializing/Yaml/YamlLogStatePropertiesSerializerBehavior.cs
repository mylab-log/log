using MyLab.Log.Core;
using MyLab.Log.ExceptionModel;
using MyLab.Log.Serializing;
using MyLab.Log.Serializing.Yaml;
using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace UnitTests.Serializing.Yaml;

public class YamlLogStatePropertiesSerializerBehavior
{
    [Fact]
    public void ShouldWriteFacts()
    {
        // Arrange
        const int itemId = 123;
        const string userName = "foo-user";
        const string expected = "Facts:\r\n  item-id: 123\r\n  user-name: foo-user\r\n";

        var properties = new LogStateProperties();
        properties.Facts.Add(new LogFact("item-id", itemId));
        properties.Facts.Add(new LogFact("user-name", userName));

        // Act
        var yaml = new YamlSerializer(Colorizing.Disabled).Serialize(properties);

        // Assert
        Assert.Equal(expected, yaml);
    }

    [Fact]
    public void ShouldWriteException()
    {
        // Arrange
        const string message = "disk offline";

        var exception = new InvalidOperationException(message);
        var dto = ExceptionDescription.Create(exception);
        var properties = new LogStateProperties
        {
            Exception = dto
        };

        // Act
        var yaml = new YamlSerializer(Colorizing.Disabled).Serialize(properties);

        var hashLine = "Hash: " + dto.Hash;
        var typeLine = "Type: " + exception.GetType().FullName;

        // Assert
        Assert.Contains("Exception:", yaml);
        Assert.Contains("Message: " + message, yaml);
        Assert.Contains(hashLine, yaml);
        Assert.Contains(typeLine, yaml);
        Assert.DoesNotContain("StackTrace", yaml);
        Assert.DoesNotContain("Inner:", yaml);
        Assert.DoesNotContain("Aggregated:", yaml);
        Assert.Contains("Facts: {}", yaml);
    }

    [Fact]
    public void ShouldFormatDateTimeFact()
    {
        // Arrange
        var moment = new DateTime(2024, 5, 6, 7, 8, 9, 10, DateTimeKind.Utc);
        var momentText = moment.ToString(Formats.DateTime);

        var properties = new LogStateProperties();
        properties.Facts.Add(new LogFact("moment", moment));

        // Act
        var yaml = new YamlSerializer(Colorizing.Disabled).Serialize(properties);

        var document = yaml.Replace("\r\n", "\n");

        // Assert
        Assert.Contains("moment: " + momentText, document);
        Assert.DoesNotContain(momentText + "0", document);
    }

    [Fact]
    public void ShouldFormatUriFact()
    {
        // Arrange
        const string address = "https://example.com/a";

        var link = new Uri(address);
        var properties = new LogStateProperties();
        properties.Facts.Add(new LogFact("link", link));

        // Act
        var yaml = new YamlSerializer(Colorizing.Disabled).Serialize(properties);

        // Assert
        Assert.Contains("link: " + link, yaml);
    }

    [Fact]
    public void ShouldFormatByteArrayAsBase64()
    {
        // Arrange
        var payload = new byte[] { 1, 2, 3, 4 };
        var encoded = Convert.ToBase64String(payload);

        var properties = new LogStateProperties();
        properties.Facts.Add(new LogFact("payload", payload));

        // Act
        var yaml = new YamlSerializer(Colorizing.Disabled).Serialize(properties);

        // Assert
        Assert.Contains("payload: " + encoded, yaml);
    }

    [Fact]
    public void ShouldMarkEmptyByteArray()
    {
        // Arrange
        var properties = new LogStateProperties();
        properties.Facts.Add(new LogFact("empty-bin", Array.Empty<byte>()));

        // Act
        var yaml = new YamlSerializer(Colorizing.Disabled).Serialize(properties);

        var document = yaml.Replace("\r\n", "\n");

        // Assert
        Assert.Contains("empty-bin: '[empty-bin]'", document);
    }

    [Fact]
    public void ShouldWriteLogSerializableAsLogString()
    {
        // Arrange
        const string ticketId = "42";

        var properties = new LogStateProperties();
        properties.Facts.Add(new LogFact("ticket", new Ticket(ticketId)));

        // Act
        var yaml = new YamlSerializer(Colorizing.Disabled).Serialize(properties);

        // Assert
        Assert.Contains("ticket: ticket:" + ticketId, yaml);
        Assert.DoesNotContain("should-not-appear", yaml);
    }

    [Fact]
    public void ShouldWriteNullFactAsNullMarker()
    {
        // Arrange
        var properties = new LogStateProperties();
        properties.Facts.Add(new LogFact("note", null));

        // Act
        var yaml = new YamlSerializer(Colorizing.Disabled).Serialize(properties);

        var document = yaml.Replace("\r\n", "\n");

        // Assert
        Assert.Contains("note: '[null]'", document);
    }

    [Fact]
    public void ShouldWriteErrorDocumentWhenValueCannotBeSerialized()
    {
        // Arrange
        var properties = new LogStateProperties();
        properties.Facts.Add(new LogFact("bad", new BrokenYaml()));

        // Act
        var yaml = new YamlSerializer(Colorizing.Disabled).Serialize(properties);

        // Assert
        Assert.Contains("LogSerializationError", yaml);
        Assert.Contains("yaml-fail", yaml);
        Assert.Contains("InvalidOperationException", yaml);
    }

    [Fact]
    public void ShouldFormatReadOnlyMemoryAsBase64()
    {
        // Arrange
        var payload = new byte[] { 1, 2, 3, 4 };
        var encoded = Convert.ToBase64String(payload);
        ReadOnlyMemory<byte> memory = payload;

        var properties = new LogStateProperties();
        properties.Facts.Add(new LogFact("payload", memory));

        // Act
        var yaml = new YamlSerializer(Colorizing.Disabled).Serialize(properties);

        // Assert
        Assert.Contains("payload: " + encoded, yaml);
    }

    [Fact]
    public void ShouldMarkByteArrayLongerThanLimit()
    {
        // Arrange
        var payload = new byte[1025];
        var properties = new LogStateProperties();
        properties.Facts.Add(new LogFact("payload", payload));

        // Act
        var yaml = new YamlSerializer(Colorizing.Disabled).Serialize(properties);

        // Assert
        Assert.Contains("[binary >1024 bytes]", yaml);
        Assert.DoesNotContain(Convert.ToBase64String(payload), yaml);
    }

    [Fact]
    public void ShouldReplaceThrowingPropertyWithErrorText()
    {
        // Arrange
        var value = new ThrowingProperty();

        // Act
        var yaml = new YamlSerializer(Colorizing.Disabled).Serialize(value);

        // Assert
        Assert.Contains("Ok: fine", yaml);
        Assert.Contains("[(InvalidOperationException) getter-fail]", yaml);
        Assert.DoesNotContain("LogSerializationError", yaml);
    }

    sealed class Ticket(string id) : ILogSerializable
    {
        public string Secret => "should-not-appear";

        public string ToLogString() => "ticket:" + id;
    }

    sealed class ThrowingProperty
    {
        public string Ok => "fine";

        public string Bad => throw new InvalidOperationException("getter-fail");
    }

    sealed class BrokenYaml : IYamlConvertible
    {
        public void Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
            => throw new NotSupportedException();

        public void Write(IEmitter emitter, ObjectSerializer nestedObjectSerializer)
            => throw new InvalidOperationException("yaml-fail");
    }
}
