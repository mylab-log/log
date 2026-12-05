using MyLab.Log.ExceptionModel;

namespace MyLab.Log.Core;

public class LogStateProperties
{
    public LogFactCollection Facts { get; } = [];
    public ExceptionDescription? Exception { get; set; }

    public object ToAnon() => new
    {
        Exception,
        Facts = Facts.Count != 0
            ? Facts
            : null
    };

    public bool IsEmpty() => Facts.Count == 0 && Exception == null;
}