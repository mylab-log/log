using System.Collections;

namespace MyLab.Log.Core;

public class LogFactValue : IEnumerable<object>
{
    public object? Value { get; init; }
    public bool IsArray { get; init; }

    LogFactValue(object? value, bool isArray)
    {
        Value = value;
        IsArray = isArray;
    }

    public static LogFactValue CreateSimple(object? value)
    {
        return new LogFactValue(value, false);
    }

    public static LogFactValue CreateArray(LogFactValue initial, LogFactValue addition)
    {
        if (initial == null) throw new ArgumentNullException(nameof(initial));
        if (addition == null) throw new ArgumentNullException(nameof(addition));

        var values = new List<object?>();

        //if (initial.Value != null)
        //{
        //    if (initial.IsArray)
        //        values.AddRange((IEnumerable<object>)initial.Value);
        //    else
        //        values.Add(initial.Value);
        //}

        //if (addition.Value != null)
        //{
        //    if (addition.IsArray)
        //        values.AddRange((IEnumerable<object>)addition.Value);
        //    else
        //        values.Add(addition.Value);
        //}

    
        if (initial is { IsArray: true, Value: not null })
            values.AddRange((IEnumerable<object>)initial.Value);
        else
            values.Add(initial.Value);
    
        if (addition is { IsArray: true, Value: not null })
            values.AddRange((IEnumerable<object>)addition.Value);
        else
            values.Add(addition.Value);
    

        return new LogFactValue(values.ToArray(), true);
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