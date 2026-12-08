using MyLab.Log.Core;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;

namespace MyLab.Log.Serializing.Yaml.Converters;

class LogFactsConverter : IYamlTypeConverter
{
    public bool Accepts(Type type)
    {
        return type == typeof(LogFactCollection);
    }

    public object? ReadYaml(IParser parser, Type type, ObjectDeserializer deserializer)
    {
        throw new NotImplementedException();
    }

    public void WriteYaml(IEmitter emitter, object? value, Type type, ObjectSerializer serializer)
    {
        if (value == null) throw new ArgumentNullException(nameof(value));
        var facts = (LogFactCollection)value;

        emitter.Emit(new MappingStart());
        foreach (var fact in facts)
        {
            emitter.Emit(new Scalar(fact.Name));
            serializer(fact.Value);
        }
        emitter.Emit(new MappingEnd());
    }
}