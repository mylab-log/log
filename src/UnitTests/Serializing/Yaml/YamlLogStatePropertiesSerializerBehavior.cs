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
        (properties.Facts ??= new LogFacts()).AddFacts(
            new Dictionary<string, LogFactValue>
            {
                ["item-id"] = LogFactValue.CreateSimple(itemId),
                ["user-name"] = LogFactValue.CreateSimple(userName)
            });

        // Act
        var yaml = YamlLogStatePropertiesSerializer.Serialize(properties);

        // Assert
        Assert.Equal(expected, yaml);
    }

    [Fact]
    public void ShouldWriteException()
    {
        // Arrange
        const string message = "disk offline";

        var exception = new InvalidOperationException(message);
        var dto = ExceptionDto.Create(exception);
        var properties = new LogStateProperties
        {
            Exception = dto
        };

        // Act
        var yaml = YamlLogStatePropertiesSerializer.Serialize(properties);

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
        Assert.DoesNotContain("Facts:", yaml);
    }

    [Fact]
    public void ShouldFormatDateTimeFact()
    {
        // Arrange
        var moment = new DateTime(2024, 5, 6, 7, 8, 9, 10, DateTimeKind.Utc);
        var momentText = moment.ToString(Formats.DateTime);

        var properties = new LogStateProperties();
        (properties.Facts ??= new LogFacts()).AddFacts(
            new Dictionary<string, LogFactValue>
            {
                ["moment"] = LogFactValue.CreateSimple(moment)
            });

        // Act
        var yaml = YamlLogStatePropertiesSerializer.Serialize(properties);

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
        (properties.Facts ??= new LogFacts()).AddFacts(
            new Dictionary<string, LogFactValue>
            {
                ["link"] = LogFactValue.CreateSimple(link)
            });

        // Act
        var yaml = YamlLogStatePropertiesSerializer.Serialize(properties);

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
        (properties.Facts ??= new LogFacts()).AddFacts(
            new Dictionary<string, LogFactValue>
            {
                ["payload"] = LogFactValue.CreateSimple(payload)
            });

        // Act
        var yaml = YamlLogStatePropertiesSerializer.Serialize(properties);

        // Assert
        Assert.Contains("payload: " + encoded, yaml);
    }

    [Fact]
    public void ShouldMarkEmptyByteArray()
    {
        // Arrange
        var properties = new LogStateProperties();
        (properties.Facts ??= new LogFacts()).AddFacts(
            new Dictionary<string, LogFactValue>
            {
                ["empty-bin"] = LogFactValue.CreateSimple(Array.Empty<byte>())
            });

        // Act
        var yaml = YamlLogStatePropertiesSerializer.Serialize(properties);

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
        (properties.Facts ??= new LogFacts()).AddFacts(
            new Dictionary<string, LogFactValue>
            {
                ["ticket"] = LogFactValue.CreateSimple(new Ticket(ticketId))
            });

        // Act
        var yaml = YamlLogStatePropertiesSerializer.Serialize(properties);

        // Assert
        Assert.Contains("ticket: ticket:" + ticketId, yaml);
        Assert.DoesNotContain("should-not-appear", yaml);
    }

    [Fact]
    public void ShouldWriteNullFactAsNullMarker()
    {
        // Arrange
        var properties = new LogStateProperties();
        (properties.Facts ??= new LogFacts()).AddFacts(
            new Dictionary<string, LogFactValue>
            {
                ["note"] = LogFactValue.CreateSimple(null!)
            });

        // Act
        var yaml = YamlLogStatePropertiesSerializer.Serialize(properties);

        var document = yaml.Replace("\r\n", "\n");

        // Assert
        Assert.Contains("note: '[null]'", document);
    }

    [Fact]
    public void ShouldWriteErrorDocumentWhenValueCannotBeSerialized()
    {
        // Arrange
        var properties = new LogStateProperties();
        (properties.Facts ??= new LogFacts()).AddFacts(
            new Dictionary<string, LogFactValue>
            {
                ["bad"] = LogFactValue.CreateSimple(new BrokenYaml())
            });

        // Act
        var yaml = YamlLogStatePropertiesSerializer.Serialize(properties);

        // Assert
        Assert.Contains("LogSerializationError", yaml);
        Assert.Contains("yaml-fail", yaml);
        Assert.Contains("InvalidOperationException", yaml);
    }

    sealed class Ticket(string id) : ILogSerializable
    {
        public string Secret => "should-not-appear";

        public string ToLogString() => "ticket:" + id;
    }

    sealed class BrokenYaml : IYamlConvertible
    {
        public void Read(IParser parser, Type expectedType, ObjectDeserializer nestedObjectDeserializer)
            => throw new NotSupportedException();

        public void Write(IEmitter emitter, ObjectSerializer nestedObjectSerializer)
            => throw new InvalidOperationException("yaml-fail");
    }
}
