using System.Linq.Expressions;
using Microsoft.Extensions.Logging;
using MyLab.Log.Core;
using MyLab.Log.ExceptionModel;
using MyLab.Log.Formatters.MyLab2;

namespace MyLab.Log.Fluent;

/// <summary>
/// Log entry under construction.
/// </summary>
/// <param name="Logger">Logger that <see cref="Write"/> sends the entry to.</param>
/// <param name="Message">Entry text.</param>
/// <param name="Level">Entry level.</param>
/// <param name="Exception">Exception to attach. Omitted when <see langword="null"/>.</param>
/// <param name="EventId">Event identifier. Omitted when <see langword="null"/>.</param>
/// <param name="Facts">Facts collected so far.</param>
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

    /// <summary>
    /// Sets the event identifier.
    /// </summary>
    /// <param name="eventId">Event identifier.</param>
    public FluentLogExpression WithId(EventId eventId) => this with { EventId = eventId };

    /// <summary>
    /// Adds a condition fact rendered from <paramref name="condition"/>.
    /// </summary>
    /// <param name="condition">Condition expression.</param>
    public FluentLogExpression AndFactIs(Expression<Func<bool>> condition)
        => AndFactIs(FactBuilding.CreateCondition(condition));

    /// <summary>
    /// Adds a condition fact with the given text.
    /// </summary>
    /// <param name="condition">Condition text.</param>
    public FluentLogExpression AndFactIs(string condition)
        => AndFactIs(FactBuilding.CreateCondition(condition));

    /// <summary>
    /// Adds a named fact. Another fact with the same name is kept as well.
    /// </summary>
    /// <param name="name">Fact name.</param>
    /// <param name="value">Fact value.</param>
    public FluentLogExpression AndFactIs(string name, object? value)
        => AndFactIs(FactBuilding.Create(name, value));

    /// <summary>
    /// Adds the fact when <paramref name="condition"/> returns <see langword="true"/>.
    /// </summary>
    /// <param name="name">Fact name.</param>
    /// <param name="value">Fact value.</param>
    /// <param name="condition">Condition evaluated immediately.</param>
    public FluentLogExpression AndConditionalFactIs(string name, object? value, Func<bool> condition)
    {
        if (condition == null) throw new ArgumentNullException(nameof(condition));
        
        return condition()
            ? AndFactIs(new LogFact(name, value))
            : this;
    }

    /// <summary>
    /// Adds a fact at <see cref="LogLevel.Debug"/>.
    /// </summary>
    /// <param name="name">Fact name.</param>
    /// <param name="value">Fact value.</param>
    public FluentLogExpression AndDebugFactIs(string name, object? value)
        => AndFactIs(FactBuilding.CreateDebug(name, value));

    /// <summary>
    /// Builds the <see cref="LogState"/> without writing it.
    /// </summary>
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

    /// <summary>
    /// Writes the entry to <see cref="Logger"/>.
    /// </summary>
    public void Write() => Logger.Log(Level, EventId ?? default, Create(), null, FormatterSource.Func);

    FluentLogExpression AndFactIs(LogFact fact)
    {
        if (fact == null) throw new ArgumentNullException(nameof(fact));

        return Facts != null
            ? this with { Facts = [.. Facts, fact] }
            : this with { Facts = [fact] };
    }
}