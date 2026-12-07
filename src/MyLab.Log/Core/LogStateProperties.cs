using MyLab.Log.ExceptionModel;
using MyLab.Log.Fluent;

namespace MyLab.Log.Core;

public class LogStateProperties
{
    public LogFactCollection Facts { get; } = [];
    public ExceptionDescription? Exception { get; set; }

    public LogFactCollection ToFactCollection()
    {
        var c = new LogFactCollection();
        
        if (Exception != null)
            c.Add(new LogFact(PredefinedFacts.Exception, Exception));
        c.AddRange(Facts);

        return c;
    }

    public bool IsEmpty() => Facts.Count == 0 && Exception == null;
}