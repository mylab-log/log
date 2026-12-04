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
        // ReSharper disable once SuspiciousParameterNameInArgumentNullException
        set => _pairs[factName] = value ?? throw new ArgumentNullException(nameof(factName));
    }

    public void AddFact(string name, LogFactValue value)
    {
        if (name == null) throw new ArgumentNullException(nameof(name));
        if (value == null) throw new ArgumentNullException(nameof(value));
        
        if (_pairs.TryAdd(name, value)) return;

        _pairs[name] = LogFactValue.CreateArray(_pairs[name], value);
    }

    public void AddFacts(IEnumerable<KeyValuePair<string, LogFactValue>> facts)
    {
        foreach (var fact in facts)
        {
            AddFact(fact.Key, fact.Value);
        }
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