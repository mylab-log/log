using MyLab.Log.ExceptionModel;

namespace MyLab.Log.Core;

public class LogStateProperties
{
    public LogFacts? Facts { get; set; }
    public ExceptionDto? Exception { get; set; }
}