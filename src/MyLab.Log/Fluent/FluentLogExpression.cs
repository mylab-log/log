using System.Linq.Expressions;
using Microsoft.Extensions.Logging;
using MyLab.Log.Core;
using MyLab.Log.ExceptionModel;
using MyLab.Log.Formatters.MyLab2;

namespace MyLab.Log.Fluent;

public record FluentLogExpression
(
    ILogger Logger,
    string Message,
    LogLevel Level,
    ExceptionDescription? Exception = null,
    EventId? EventId = null,
    LogFactCollection? Facts = null
)
{
    static readonly LogStateFormatterSource FormatterSource = new LogStateFormatterSource();

    public FluentLogExpression WithId(EventId eventId) => this with { EventId = eventId };

    public FluentLogExpression AndFactIs(Expression<Func<bool>> condition)
        => AndFactIs(FactBuilding.CreateCondition(condition));

    public FluentLogExpression AndFactIs(string condition)
        => AndFactIs(FactBuilding.CreateCondition(condition));

    public FluentLogExpression AndFactIs(string name, object? value)
        => AndFactIs(FactBuilding.Create(name, value));
    

    public FluentLogExpression AndConditionalFactIs(string name, object? value, Func<bool> condition)
    {
        if (condition == null) throw new ArgumentNullException(nameof(condition));
        
        return condition()
            ? AndFactIs(new LogFact(name, value))
            : this;
    }

    public FluentLogExpression AndDebugFactIs(string name, object? value)
        => AndFactIs(FactBuilding.CreateDebug(name, value));

    public LogState Create()
    {
        var log = new LogState(Message)
        {
            Properties =
            {
                Exception = Exception
            }
        };

        if (Facts is { Count: > 0 })
        {
            log.Properties.Facts.AddRange(Facts);
        }

        return log;
    }

    public void Write() => Logger.Log(Level, EventId ?? default, Create(), null, FormatterSource.Func);

    FluentLogExpression AndFactIs(LogFact fact)
    {
        if (fact == null) throw new ArgumentNullException(nameof(fact));

        return Facts != null
            ? this with { Facts = [.. Facts, fact] }
            : this with { Facts = [fact] };
    }
}