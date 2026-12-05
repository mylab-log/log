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
    LogFactCollection? Facts = null,
    ConditionCollection? Conditions = null
)
{
    public FluentLogExpression WithId(EventId eventId) => this with { EventId = eventId };

    public FluentLogExpression AndFactIs(Expression<Func<bool>> condition)
    {
        return condition != null
            ? AndFactIs(ExtressionTools.ExpressionToString(condition))
            : throw new ArgumentNullException(nameof(condition));
    }

    public FluentLogExpression AndFactIs(string condition)
    {
        if (string.IsNullOrWhiteSpace(condition))
            throw new ArgumentException("Value cannot be null or whitespace.", nameof(condition));

        return Conditions != null 
            ? this with { Conditions = [.. Conditions, condition] }
            : this with { Conditions = [condition] };
    }

    public FluentLogExpression AndFactIs(string name, object? value)
    {
        if (name == null) throw new ArgumentNullException(nameof(name));
        
        return AndFactIs(new LogFact(name, value));
    }

    public FluentLogExpression AndConditionalFactIs(string name, object? value, Func<bool> condition)
    {
        if (name == null) throw new ArgumentNullException(nameof(name));
        if (condition == null) throw new ArgumentNullException(nameof(condition));
        
        return condition()
            ? AndFactIs(new LogFact(name, value))
            : this;
    }

    public FluentLogExpression AndDebugFactIs(string name, object? value)
        => name == null 
            ? throw new ArgumentNullException(nameof(name)) 
            : AndFactIs(new LogFact(name, value, LogLevel.Debug));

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

        if (Conditions is { Count: > 0 })
        {
            log.Properties.Facts.Add(new LogFact
            (
                PredefinedFacts.Conditions,
                Conditions.ToArray()
            ));
        }

        return log;
    }

    public void Write() => Logger.Log(Level, EventId ?? default, Create(), null, LogStateFormatter.Func);

    FluentLogExpression AndFactIs(LogFact fact)
    {
        if (fact == null) throw new ArgumentNullException(nameof(fact));

        return Facts != null
            ? this with { Facts = [.. Facts, fact] }
            : this with { Facts = [fact] };
    }
}