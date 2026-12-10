namespace MyLab.Log.Core;

/// <summary>
/// Log entry passed to <see cref="Microsoft.Extensions.Logging.ILogger"/>.
/// </summary>
/// <param name="message">Text of the log entry.</param>
public class LogState(string message)
{
    /// <summary>
    /// Text of the log entry.
    /// </summary>
    public string Message { get; } = message;

    /// <summary>
    /// Facts and exception attached to the entry.
    /// </summary>
    public LogStateProperties Properties { get; } = new ();
}