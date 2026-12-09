using MyLab.Log.Core;
using System.Text;

namespace MyLab.Log.Formatters.MyLab2;

class LogStateFormatterSource
{
    static readonly LogMessageContentWriter LogStateWriter = new(Colorizing.Disabled);

    public Func<LogState, Exception?, string> Func => (logState, e) =>
    {
        if (e != null && logState.Properties.Exception == null)
            logState.Properties.Exception = e;

        var sb = new StringBuilder();

        LogStateWriter.WriteContent(logState, sb);

        return sb.ToString();
    };
}