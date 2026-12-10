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
    /// <param name="origin">Facts to copy.</param>
    public LogFactCollection(IEnumerable<LogFact> origin)
        :base(origin)
    {
    }

    /// <summary>
    /// Returns the first fact with <paramref name="name"/>, or <see langword="null"/>.
    /// </summary>
    public LogFact? FirstByNameOrDefault(string name) => this.FirstOrDefault(f => f.Name == name);

    /// <summary>
    /// Returns the only fact with <paramref name="name"/>, or <see langword="null"/> when none match.
    /// </summary>
    public LogFact? SingleByNameOrDefault(string name) => this.SingleOrDefault(f => f.Name == name);

    /// <summary>
    /// Returns the only fact with <paramref name="name"/>.
    /// </summary>
    public LogFact SingleByName(string name) => this.Single(f => f.Name == name);

    /// <summary>
    /// Returns every fact with <paramref name="name"/>.
    /// </summary>
    public IEnumerable<LogFact> WhereWithNameOrDefault(string name) => this.Where(f => f.Name == name);
}