using System.Collections;
using MyLab.Log.Core;

namespace MyLab.Log.ExceptionModel;

/// <summary>
/// Provides log tolls for an <see cref="Exception"/>
/// </summary>
public class ExceptionLogData
{
    const string FactsKey = "facts";
    const string DataFactsKey = "data-entries";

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
        if (_e.Data.Contains(FactsKey))
        {
            exceptionFacts = (LogFacts)_e.Data[FactsKey];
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
    public LogFacts GetFacts()
    {
        LogFacts facts = null;

        var dataEntries = new Dictionary<string, object>();

        foreach (DictionaryEntry entry in _e.Data)
        {
            if (entry.Key is string strKey)
            {
                if (strKey == FactsKey && entry.Value is LogFacts entryFacts)
                {
                    facts = new LogFacts(entryFacts);
                }
                else
                {
                    dataEntries.Add(strKey, entry.Value);
                }
            }    
        }

        if (facts == null) facts = new LogFacts();

        if (dataEntries.Count > 0)
        {
            facts.Add(DataFactsKey, dataEntries);
        }

        return facts;
    }
}