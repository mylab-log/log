using YamlDotNet.Core;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.TypeInspectors;

namespace MyLab.Log.Serializing.Yaml;

class PropertyExceptionWrapper(ITypeInspector innerInspector) : TypeInspectorSkeleton
{
    public override string GetEnumName(Type enumType, string name)
    {
        throw new NotImplementedException();
    }

    public override string GetEnumValue(object enumValue)
    {
        throw new NotImplementedException();
    }

    public override bool HasParseMethod(Type type)
    {
        throw new NotImplementedException();
    }

    public override object? Parse(string value, Type expectedType)
    {
        throw new NotImplementedException();
    }

    public override IEnumerable<IPropertyDescriptor> GetProperties(Type type, object? container)
    {
        return innerInspector
            .GetProperties(type, container)
            .Select(p => new ExceptionPropertyWrappedDescriptor(p));
    }

    class ExceptionPropertyWrappedDescriptor(IPropertyDescriptor inner) : IPropertyDescriptor
    {
        public string Name => inner.Name;
        public bool AllowNulls { get; set;  }
        public bool CanWrite => inner.CanWrite;
        public Type Type => inner.Type;
        public Type? TypeOverride
        {
            get => inner.TypeOverride;
            set => inner.TypeOverride = value;
        }
        public int Order
        {
            get => inner.Order;
            set => inner.Order = value;
        }
        public ScalarStyle ScalarStyle
        {
            get => inner.ScalarStyle;
            set => inner.ScalarStyle = value;
        }

        public bool Required { get; set; }
        public Type? ConverterType { get; set; }

        public T? GetCustomAttribute<T>() where T : Attribute
        {
            return inner.GetCustomAttribute<T>();
        }

        public IObjectDescriptor Read(object target)
        {
            try
            {
                return inner.Read(target);
            }
            catch (Exception e)
            {
                var msg = PropertyExceptionFormatter.ExceptionToString(e);
                return new ObjectDescriptor(msg, typeof(string), typeof(string));
            }
        }

        public void Write(object target, object? value)
        {
            inner.Write(target, value);
        }
    }
}