using System.Collections;
using System.Collections.ObjectModel;

namespace MyLab.Log.Core;

/// <summary>
/// Stores log facts
/// </summary>
public class LogFactCollection : List<LogFact>
{
    /// <summary>
    /// Initializes a new instance of <see cref="LogFactCollection"/>
    /// </summary>
    public LogFactCollection()
    {
    }

    /// <summary>
    /// Initializes a new instance of <see cref="LogFactCollection"/>
    /// </summary>
    public LogFactCollection(IEnumerable<LogFact> origin)
        :base(origin)
    {
    }

    public LogFact? FirstByNameOrDefault(string name) => this.FirstOrDefault(f => f.Name == name);

    public LogFact? SingleByNameOrDefault(string name) => this.SingleOrDefault(f => f.Name == name);

    public LogFact SingleByName(string name) => this.Single(f => f.Name == name);

    public IEnumerable<LogFact> WhereWithNameOrDefault(string name) => this.Where(f => f.Name == name);
}