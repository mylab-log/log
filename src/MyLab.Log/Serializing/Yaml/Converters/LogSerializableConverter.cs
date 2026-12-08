using System;
using MyLab.Log.Core;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;

namespace MyLab.Log.Serializing.Yaml.Converters
{
    class LogSerializableConverter : IYamlTypeConverter
    {
        public bool Accepts(Type type)
        {
            return typeof(ILogSerializable).IsAssignableFrom(type);
        }

        public object ReadYaml(IParser parser, Type type, ObjectDeserializer deserializer)
        {
            throw new NotImplementedException();
        }

        public void WriteYaml(IEmitter emitter, object? value, Type type, ObjectSerializer serializer)
        {
            if (value == null) throw new ArgumentNullException(nameof(value));

            emitter.Emit(new Scalar(((ILogSerializable)value).ToLogString()));
        }
    }
}