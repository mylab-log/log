using MyLab.Log.Serializing.Yaml.Converters;
using YamlDotNet.Serialization;

namespace MyLab.Log.Serializing.Yaml;

public static class YamlSerializer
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
        .WithTypeConverter(new LogFactsConverter())
        .WithEventEmitter(nextEmitter => new NullStringsEventEmitter(nextEmitter))
        .ConfigureDefaultValuesHandling(DefaultValuesHandling.OmitNull)
        .WithNewLine("\r\n")
        .Build();

    public static string Serialize(object target)
    {
        try
        {
            return SerializeCore(target);
        }
        catch (Exception e)
        {
            var serializationError = new SerializationError
            {
                LogSerializationError = PropertyExceptionFormatter.ExceptionToString(e)
            };

            return SerializeCore(serializationError);
        }
    }

    static string SerializeCore(object obj)
    {
        var markupEmitter = new SpectreMarkupEmitter();
        Serializer.Serialize(markupEmitter, obj);
        return markupEmitter.GetMarkup();
    }
}