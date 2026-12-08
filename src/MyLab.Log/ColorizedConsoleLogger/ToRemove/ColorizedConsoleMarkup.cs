using System.Text;
using Microsoft.Extensions.Logging;
using MyLab.Log.Core;
using MyLab.Log.Formatters.MyLab2;
using MyLab.Log.Serializing.Yaml;
using Spectre.Console;

namespace MyLab.Log.ColorizedConsoleLogger.ToRemove;

static class ColorizedConsoleMarkup
{
    const string DefaultTimeStampFormat = "HH:mm:ss.fff";

    public static string Build(
        LogLevel logLevel,
        string category,
        EventId eventId,
        LogState logState,
        ColorizedConsoleLoggerOptions options,
        DateTimeOffset now)
    {
        var builder = new StringBuilder();

        AppendHeader(builder, logLevel, category, eventId, options, now);
        AppendBody(builder, logState, options.SingleLine);

        return builder.ToString();
    }

    static void AppendHeader(
        StringBuilder builder,
        LogLevel logLevel,
        string category,
        EventId eventId,
        ColorizedConsoleLoggerOptions options,
        DateTimeOffset now)
    {
        var timestamp = now.ToString(options.TimestampFormat ?? DefaultTimeStampFormat);
        var categoryText = ShortCategory(category);

        if (eventId.Id != 0)
            categoryText += ":" + eventId.Id;

        builder.Append("[grey]");
        builder.Append(Markup.Escape($"[{timestamp}]"));
        builder.Append("[/] ");
        builder.Append(LevelMarkup(logLevel));
        builder.Append(": [grey]");
        builder.Append(Markup.Escape($"[{categoryText}]"));
        builder.Append("[/] ");
    }

    static void AppendBody(StringBuilder builder, LogState logState, bool singleLine)
    {
        var message = logState.Message.Replace("\n", " ");
        LogStateProperties? details = logState.Properties;

        if (ShortFactText.TryFormat(logState.Properties.Facts, out var shortFacts))
        {
            details = logState.Properties.Exception == null
                ? null
                : new LogStateProperties { Exception = logState.Properties.Exception };
        }
        else
        {
            shortFacts = null;
            if (logState.Properties.IsEmpty())
                details = null;
        }

        builder.Append("[bold white]");
        builder.Append(Markup.Escape(message));
        builder.Append("[/]");

        if (shortFacts != null)
        {
            builder.Append(' ');
            builder.Append(Markup.Escape($"[{shortFacts}]"));
        }

        if (singleLine || details == null || details.IsEmpty())
            return;

        var yaml = YamlSerializer.Serialize(details.ToFactCollection()).TrimEnd('\r', '\n');
        builder.Append('\n');
        builder.Append(Indent(yaml));
    }

    static string Indent(string origin)
    {
        const string shift = "  ";
        return shift + origin.Replace("\n", "\n" + shift);
    }

    static string ShortCategory(string category)
    {
        var separator = category.LastIndexOf('.');
        return separator >= 0
            ? category[(separator + 1)..]
            : category;
    }

    static string LevelMarkup(LogLevel logLevel) => logLevel switch
    {
        LogLevel.Trace => "[grey on black]trce[/]",
        LogLevel.Debug => "[grey on black]dbug[/]",
        LogLevel.Information => "[green on black]info[/]",
        LogLevel.Warning => "[bold yellow on black]warn[/]",
        LogLevel.Error => "[black on red]fail[/]",
        LogLevel.Critical => "[bold white on red]crit[/]",
        _ => Markup.Escape(logLevel.ToString())
    };
}
