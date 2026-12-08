using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;

namespace MyLab.Log.Serializing.Yaml.Converters
{
    class ReflectionConverter : IYamlTypeConverter
    {
        public bool Accepts(Type type)
        {
            return type.Namespace?.StartsWith("System.Reflection") ?? false;
        }

        public object ReadYaml(IParser parser, Type type, ObjectDeserializer deserializer)
        {
            throw new NotImplementedException();
        }

        public void WriteYaml(IEmitter emitter, object? value, Type type, ObjectSerializer serializer)
        {
            if (value == null) throw new ArgumentNullException(nameof(value));

            emitter.Emit(new Scalar(value.ToString()!));
        }
    }
}