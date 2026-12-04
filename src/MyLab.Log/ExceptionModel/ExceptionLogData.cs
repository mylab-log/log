using MyLab.Log.Core;

namespace MyLab.Log.ExceptionModel;

/// <summary>
/// Provides log tolls for an <see cref="Exception"/>
/// </summary>
public class ExceptionLogData
{
    const string FactsKey = "facts";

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
    public void AddFact(string factName, object factValue)
    {
        LogFacts exceptionFacts;

        if (_e.Data.Contains(FactsKey) && _e.Data[FactsKey] is LogFacts entryFacts)
        {
            exceptionFacts = entryFacts;
        }
        else
        {
            exceptionFacts = new LogFacts();
            _e.Data.Add(FactsKey, exceptionFacts);
        }

        if (exceptionFacts.ContainsKey(factName))
        {
            exceptionFacts[factName] = factValue;
        }
        else
        {
            exceptionFacts.Add(factName, factValue);
        }
    }

    /// <summary>Gets conditions for Exception</summary>
    public LogFacts? GetFacts()
        => _e.Data.Contains(FactsKey) && _e.Data[FactsKey] is LogFacts entryFacts
            ? entryFacts
            : null;
}