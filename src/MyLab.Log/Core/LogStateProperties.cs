using MyLab.Log.ExceptionModel;
using MyLab.Log.Fluent;

namespace MyLab.Log.Core;

/// <summary>
/// Facts and exception of a <see cref="LogState"/>.
/// </summary>
public class LogStateProperties
{
    /// <summary>
    /// Facts attached to the entry.
    /// </summary>
    public LogFactCollection Facts { get; } = [];

    /// <summary>
    /// Exception attached to the entry.
    /// </summary>
    public ExceptionDescription? Exception { get; set; }

    /// <summary>
    /// Returns the exception as a fact followed by <see cref="Facts"/>.
    /// </summary>
    public LogFactCollection ToFactCollection()
    {
        var c = new LogFactCollection();
        
        if (Exception != null)
            c.Add(new LogFact(PredefinedFacts.Exception, Exception));
        c.AddRange(Facts);

        return c;
    }

    /// <summary>
    /// <see langword="true"/> when there are no facts and no exception.
    /// </summary>
    public bool IsEmpty() => Facts.Count == 0 && Exception == null;
}