using System.Xml;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;

namespace MyLab.Log.Serializing.Yaml.Converters;

//class JTokenConverter : IYamlTypeConverter
//{
//    public bool Accepts(Type type)
//    {
//        return typeof(JToken).IsAssignableFrom(type);
//    }

//    public object ReadYaml(IParser parser, Type type)
//    {
//        throw new NotImplementedException();
//    }

//    public void WriteYaml(IEmitter emitter, object value, Type type)
//    {
//        var str = ((JToken)value).ToString(Formatting.Indented).Replace("\r\n", "\n");
//        emitter.Emit(new Scalar(str));
//    }
//}