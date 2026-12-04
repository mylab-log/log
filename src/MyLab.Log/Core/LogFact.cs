using Microsoft.Extensions.Logging;
using System.Collections;

namespace MyLab.Log.Core;

public class LogFact : IEnumerable<object>
{
    public object? Value { get; init; }
    public bool IsArray { get; init; }

    public LogLevel Level { get; set; } = LogLevel.None;

    LogFact(object? value, bool isArray)
    {
        Value = value;
        IsArray = isArray;
    }

    public static LogFact CreateSimple(object? value)
    {
        return new LogFact(value, false);
    }

    public static LogFact CreateArray(LogFact initial, LogFact addition)
    {
        if (initial == null) throw new ArgumentNullException(nameof(initial));
        if (addition == null) throw new ArgumentNullException(nameof(addition));

        var values = new List<object?>();
    
        if (initial is { IsArray: true, Value: not null })
            values.AddRange((IEnumerable<object>)initial.Value);
        else
            values.Add(initial.Value);
    
        if (addition is { IsArray: true, Value: not null })
            values.AddRange((IEnumerable<object>)addition.Value);
        else
            values.Add(addition.Value);
    

        return new LogFact(values.ToArray(), true);
    }

    public IEnumerator<object> GetEnumerator()
    {
        return Value == null 
            ? throw new InvalidOperationException("Log fact value is null") 
            : ((IEnumerable<object>)Value).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}