using System.Text;
using MyLab.Log.Core;

namespace MyLab.Log.Serializing.SeparatedString;

static class SeparatedStringFactsSrializer
{
    public static bool IsSupportedType(Type? type) =>
        type == null ||
        type.IsPrimitive ||
        type == typeof(string) ||
        type == typeof(Guid) ||
        type == typeof(DateTime) ||
        type == typeof(DateTimeOffset) ||
        type == typeof(TimeSpan);

    public static string Serialize(LogFactCollection facts)
    {
        var sb = new StringBuilder();

        foreach (var fact in facts)
        {
            if(sb.Length != 0) sb.Append(", ");
            sb.Append($"{fact.Name}={ToStringVal(fact.Value)}");
        }

        return sb.ToString();
    }

    static string ToStringVal(object? value)
    {
        if (value == null) return "null";
        
        if (value.GetType().IsPrimitive) return value.ToString()!;
        if (value is string strVal) return $"\"{strVal}\"";
        if (value is Guid guidVal) return guidVal.ToString(Formats.Guid);
        if (value is DateTime dtVal) return dtVal.ToString(Formats.DateTime);
        if (value is DateTimeOffset dtOffsetVal) return dtOffsetVal.ToString(Formats.DateTime);
        if (value is TimeSpan tsVal) return tsVal.ToString(Formats.TimeSpan);
        return "unsupported";
    }
}