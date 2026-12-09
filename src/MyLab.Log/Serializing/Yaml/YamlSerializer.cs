using MyLab.Log.Core;
using MyLab.Log.Serializing.Yaml.Converters;
using YamlDotNet.Serialization;

namespace MyLab.Log.Serializing.Yaml;

class YamlSerializer(Colorizing colorizing)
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

    public string Serialize(object target)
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
    
    string SerializeCore(object obj)
    {
        var markupEmitter = new SpectreMarkupEmitter(colorizing);
        Serializer.Serialize(markupEmitter, obj);
        return markupEmitter.GetMarkup();
    }
}