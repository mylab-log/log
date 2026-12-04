using MyLab.Log.Core;
using YamlDotNet.Serialization;

namespace MyLab.Log.Serializing.Yaml;

/// <summary>
/// Serializes <see cref="LogStateProperties"/> into YAML format
/// </summary>
public static class YamlLogStatePropertiesSerializer
{
    static readonly ISerializer Serializer = new SerializerBuilder()
        .WithTypeInspector(inspector => new PropertyExceptionWrapper(inspector))
        .WithTypeConverter(new LogSerializableConverter())
        .WithTypeConverter(new DateTimeValueConverter())
        .WithTypeConverter(new ReflectionConverter())
        //.WithTypeConverter(new JTokenConverter())
        .WithTypeConverter(new ByteReadonlyMemoryConverter())
        .WithTypeConverter(new ByteArrayConverter())
        .WithTypeConverter(new UriValueConverter())
        .WithEventEmitter(nextEmitter => new NullStringsEventEmitter(nextEmitter))
        .ConfigureDefaultValuesHandling(DefaultValuesHandling.OmitDefaults)
        .WithNewLine("\r\n")
        .Build();

    public static string Serialize(LogStateProperties logProps)
    {
        try
        {
            return Serializer.Serialize(logProps);
        }
        catch (Exception e)
        {
            var serializationError = new SerializationError
            {
                LogSerializationError = PropertyExceptionFormatter.ExceptionToString(e)
            };

            return Serializer.Serialize(serializationError);
        }
    }
}