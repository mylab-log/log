using MyLab.Log.Core;

namespace MyLab.Log.ExceptionModel;

/// <summary>
/// Provides log tolls for an <see cref="Exception"/>
/// </summary>
public class ExceptionLogData
{
    const string FactsKey = "mylab-log-facts";

    readonly Exception _e;

    /// <summary>
    /// Initializes a new instance of <see cref="ExceptionLogData"/>
    /// </summary>
    public ExceptionLogData(Exception e)
    {
        _e = e ?? throw new ArgumentNullException(nameof(e));
    }

    /// <summary>
    /// Adds log fact into exception 
    /// </summary>
    public void AddFact(LogFact fact)
        => GetOrCreateLogCollection().Add(fact);

    /// <summary>
    /// Adds log fact into exception 
    /// </summary>
    public void AddFactRange(IEnumerable<LogFact> facts)
        => GetOrCreateLogCollection().AddRange(facts);

    /// <summary>Gets conditions for Exception</summary>
    public LogFactCollection? GetFacts()
        => _e.Data.Contains(FactsKey) && _e.Data[FactsKey] is LogFactCollection entryFacts
            ? entryFacts
            : null;

    LogFactCollection GetOrCreateLogCollection()
    {
        LogFactCollection exceptionFacts;

        if (_e.Data.Contains(FactsKey) && _e.Data[FactsKey] is LogFactCollection entryFacts)
        {
            exceptionFacts = entryFacts;
        }
        else
        {
            exceptionFacts = new LogFactCollection();
            _e.Data.Add(FactsKey, exceptionFacts);
        }

        return exceptionFacts;
    }
}