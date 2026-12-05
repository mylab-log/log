namespace MyLab.Log.Core;

public class LogState(string message)
{
    public string Message { get; } = message;
    public LogStateProperties Properties { get; } = new ();
}