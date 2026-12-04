using System.Collections;

namespace MyLab.Log.Core;

/// <summary>
/// Stores log facts
/// </summary>
public class LogFacts : IEnumerable<KeyValuePair<string, LogFact>>
{
    private readonly Dictionary<string, LogFact> _pairs;

    public int Count => _pairs.Count;

    /// <summary>
    /// Initializes a new instance of <see cref="LogFacts"/>
    /// </summary>
    public LogFacts()
    {
        _pairs = new Dictionary<string, LogFact>();
    }

    /// <summary>
    /// Initializes a new instance of <see cref="LogFacts"/>
    /// </summary>
    public LogFacts(IEnumerable<KeyValuePair<string, LogFact>> origin)
    {
        _pairs = new Dictionary<string, LogFact>(origin);
    }

    public LogFact this[string factName]
    {
        get => _pairs[factName];
        // ReSharper disable once SuspiciousParameterNameInArgumentNullException
        set => _pairs[factName] = value ?? throw new ArgumentNullException(nameof(factName));
    }

    public void AddFact(string name, LogFact value)
    {
        if (name == null) throw new ArgumentNullException(nameof(name));
        if (value == null) throw new ArgumentNullException(nameof(value));
        
        if (_pairs.TryAdd(name, value)) return;

        _pairs[name] = LogFact.CreateArray(_pairs[name], value);
    }

    public void AddFacts(IEnumerable<KeyValuePair<string, LogFact>> facts)
    {
        foreach (var fact in facts)
        {
            AddFact(fact.Key, fact.Value);
        }
    }

    public IEnumerator<KeyValuePair<string, LogFact>> GetEnumerator()
    {
        return _pairs.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}