using System.Collections;

namespace MyLab.Log.Core;

public class LogFactValue : IEnumerable<object>
{
    public object Value { get; init; }
    public bool IsArray { get; init; }

    LogFactValue(object value, bool isArray)
    {
        Value = value;
        IsArray = isArray;
    }

    public static LogFactValue CreateSimple(object value)
    {
        return new LogFactValue(value, false);
    }

    public static LogFactValue CreateArray(LogFactValue initial, LogFactValue addition)
    {
        if (initial == null) throw new ArgumentNullException(nameof(initial));
        if (addition == null) throw new ArgumentNullException(nameof(addition));

        var values = new List<object>();

        if (initial.IsArray)
            values.AddRange((IEnumerable<object>)initial.Value);
        else
            values.Add(initial.Value);

        if (addition.IsArray)
            values.AddRange((IEnumerable<object>)addition.Value);
        else
            values.Add(addition.Value);

        return new LogFactValue(values.ToArray(), true);
    }

    public IEnumerator<object> GetEnumerator()
    {
        return ((IEnumerable<object>)Value).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}