using System.Text;
using MyLab.Log.Core;

namespace MyLab.Log.Formatters.MyLab2;

static class LogStateFormatter
{
    public static readonly Func<LogState, Exception?, string> Func = (s, e) =>
    {
        var logState = TryApplyException(e, s);

        var logStateWriter = new LogStateStringWriter();
        var sb = new StringBuilder();

        logStateWriter.Write(logState, sb);

        return sb.ToString();
    };

    private static LogState TryApplyException(Exception? e, LogState s)
    {
        LogState logState = s;
        if (e != null && s.Properties?.Exception == null)
        {
            if (s.Properties == null)
                logState = logState with
                {
                    Properties = new LogStateProperties(Exception: e)
                };
            else
            {
                logState = logState with
                {
                    Properties = s.Properties with { Exception = e}
                };
            }
        }

        return logState;
    }
}