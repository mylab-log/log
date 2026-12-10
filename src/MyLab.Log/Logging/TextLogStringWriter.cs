namespace MyLab.Log.Logging;

public class TextLogStringWriter(TextWriter textWriter) : ILogStringWriter
{
    public void WriteLine(string logMessage) => textWriter.WriteLine(logMessage);

    public static implicit operator TextLogStringWriter(TextWriter textWriter) => new (textWriter);
}