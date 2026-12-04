using System.Text;
using MyLab.Log.Core;

namespace MyLab.Log.Formatters.MyLab2;

static class LogStateFormatter
{
    public static readonly Func<LogState, Exception?, string> Func = (logState, e) =>
    {
        if (e != null && logState.Properties?.Exception == null)
            (logState.Properties ??= new LogStateProperties()).Exception = e;

        var logStateWriter = new LogStateStringWriter();
        var sb = new StringBuilder();

        logStateWriter.Write(logState, sb);

        return sb.ToString();
    };
}