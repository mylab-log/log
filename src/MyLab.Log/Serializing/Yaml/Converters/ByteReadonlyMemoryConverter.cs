using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace MyLab.Log.Serializing.Yaml.Converters;

class ByteReadonlyMemoryConverter : IYamlTypeConverter
{
    public bool Accepts(Type type)
    {
        return type == typeof(ReadOnlyMemory<byte>);
    }

    public object ReadYaml(IParser parser, Type type, ObjectDeserializer deserializer)
    {
        throw new NotImplementedException();
    }

    public void WriteYaml(IEmitter emitter, object? value, Type type, ObjectSerializer serializer)
    {
        if (value == null) throw new ArgumentNullException(nameof(value));

        var byteArrSerializer = new ByteArraySerialization(emitter);
        var mem = (ReadOnlyMemory<byte>)value;
        byteArrSerializer.Write(mem.Length, mem.ToArray);
    }
}