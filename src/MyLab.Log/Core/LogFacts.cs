using System.Collections;

namespace MyLab.Log.Core;

/// <summary>
/// Stores log facts
/// </summary>
public class LogFacts : IEnumerable<KeyValuePair<string, LogFactValue>>
{
    private readonly Dictionary<string, LogFactValue> _pairs;

    public int Count => _pairs.Count;

    /// <summary>
    /// Initializes a new instance of <see cref="LogFacts"/>
    /// </summary>
    public LogFacts()
    {
        _pairs = new Dictionary<string, LogFactValue>();
    }

    /// <summary>
    /// Initializes a new instance of <see cref="LogFacts"/>
    /// </summary>
    public LogFacts(IEnumerable<KeyValuePair<string, LogFactValue>> origin)
    {
        _pairs = new Dictionary<string, LogFactValue>(origin);
    }

    public LogFactValue this[string factName]
    {
        get => _pairs[factName];
        set => _pairs[factName] = value;
    }

    public void AddFact(string name, LogFactValue value)
    {
        if (_pairs.TryAdd(name, value)) return;

        _pairs[name] = LogFactValue.CreateArray(_pairs[name], value);
    }

    public IEnumerator<KeyValuePair<string, LogFactValue>> GetEnumerator()
    {
        return _pairs.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}