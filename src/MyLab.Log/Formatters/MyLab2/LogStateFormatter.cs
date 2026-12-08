using MyLab.Log.Core;
using System.Text;

namespace MyLab.Log.Formatters.MyLab2;

static class LogStateFormatter
{
    public static readonly Func<LogState, Exception?, string> Func = (logState, e) =>
    {
        if (e != null && logState.Properties.Exception == null)
            logState.Properties.Exception = e;

        var logStateWriter = new LogMessageContentWriter();
        var sb = new StringBuilder();

        logStateWriter.WriteContent(logState, sb);

        return sb.ToString();
    };
}