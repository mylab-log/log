using MyLab.Log.Core;
using System.Linq.Expressions;
using Microsoft.Extensions.Logging;

namespace MyLab.Log.Fluent;

/// <summary>
/// Scope under construction.
/// </summary>
/// <param name="Logger">Logger that <see cref="Begin"/> opens the scope on.</param>
/// <param name="Facts">Facts collected so far.</param>
public record FluentScopeExpression(ILogger Logger, LogFactCollection? Facts = null)
{
    /// <summary>
    /// Adds a condition fact rendered from <paramref name="condition"/>.
    /// </summary>
    /// <param name="condition">Condition expression.</param>
    public FluentScopeExpression AndFactIs(Expression<Func<bool>> condition)
        => AndFactIs(FactBuilding.CreateCondition(condition));

    /// <summary>
    /// Adds a condition fact with the given text.
    /// </summary>
    /// <param name="condition">Condition text.</param>
    public FluentScopeExpression AndFactIs(string condition)
        => AndFactIs(FactBuilding.CreateCondition(condition));

    /// <summary>
    /// Adds a named fact. Another fact with the same name is kept as well.
    /// </summary>
    /// <param name="name">Fact name.</param>
    /// <param name="value">Fact value.</param>
    public FluentScopeExpression AndFactIs(string name, object? value)
        => AndFactIs(FactBuilding.Create(name, value));

    /// <summary>
    /// Adds the fact when <paramref name="condition"/> returns <see langword="true"/>.
    /// </summary>
    /// <param name="name">Fact name.</param>
    /// <param name="value">Fact value.</param>
    /// <param name="condition">Condition evaluated immediately.</param>
    public FluentScopeExpression AndConditionalFactIs(string name, object? value, Func<bool> condition)
    {
        if (condition == null) throw new ArgumentNullException(nameof(condition));

        return condition()
            ? AndFactIs(new LogFact(name, value))
            : this;
    }

    /// <summary>
    /// Adds a fact at <see cref="Microsoft.Extensions.Logging.LogLevel.Debug"/>.
    /// </summary>
    /// <param name="name">Fact name.</param>
    /// <param name="value">Fact value.</param>
    public FluentScopeExpression AndDebugFactIs(string name, object? value)
        => AndFactIs(FactBuilding.CreateDebug(name, value));

    /// <summary>
    /// Opens the scope and returns the object that closes it.
    /// </summary>
    public IDisposable Begin()
    {
        var scope = Facts ?? []; 
        return Logger.BeginScope(scope)!;
    }

    FluentScopeExpression AndFactIs(LogFact fact)
    {
        if (fact == null) throw new ArgumentNullException(nameof(fact));

        return Facts != null
            ? this with { Facts = [.. Facts, fact] }
            : this with { Facts = [fact] };
    }
}