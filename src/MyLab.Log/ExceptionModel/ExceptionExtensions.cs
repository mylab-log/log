using MyLab.Log.Core;
using System.Linq.Expressions;
using MyLab.Log.Fluent;

namespace MyLab.Log.ExceptionModel;

/// <summary>
/// Attaches log facts to an <see cref="Exception"/>.
/// </summary>
public static class ExceptionExtensions
{
    /// <summary>
    /// Adds a condition fact rendered from <paramref name="condition"/> and returns the same exception.
    /// </summary>
    /// <param name="exception">Exception that stores the fact.</param>
    /// <param name="condition">Condition expression.</param>
    public static Exception AndFactIs(this Exception exception, Expression<Func<bool>> condition)
    {
        var logData = new ExceptionLogData(exception);
        
        logData.AddFact(FactBuilding.CreateCondition(condition));

        return exception;
    }

    /// <summary>
    /// Adds a condition fact with the given text and returns the same exception.
    /// </summary>
    /// <param name="exception">Exception that stores the fact.</param>
    /// <param name="condition">Condition text.</param>
    public static Exception AndFactIs(this Exception exception, string condition)
    {
        var logData = new ExceptionLogData(exception);

        logData.AddFact(FactBuilding.CreateCondition(condition));

        return exception;
    }

    /// <summary>
    /// Adds a named fact and returns the same exception.
    /// </summary>
    /// <param name="exception">Exception that stores the fact.</param>
    /// <param name="name">Fact name.</param>
    /// <param name="value">Fact value.</param>
    public static Exception AndFactIs(this Exception exception, string name, object? value)
    {
        var logData = new ExceptionLogData(exception);

        logData.AddFact(FactBuilding.Create(name, value));

        return exception;
    }

    /// <summary>
    /// Adds the fact when <paramref name="condition"/> returns <see langword="true"/>, and returns the same exception.
    /// </summary>
    /// <param name="exception">Exception that stores the fact.</param>
    /// <param name="name">Fact name.</param>
    /// <param name="value">Fact value.</param>
    /// <param name="condition">Condition evaluated immediately.</param>
    public static Exception AndConditionalFactIs(this Exception exception, string name, object? value, Func<bool> condition)
    {
        if (condition == null) throw new ArgumentNullException(nameof(condition));
        if (!condition()) return exception;

        var logData = new ExceptionLogData(exception);

        logData.AddFact(FactBuilding.Create(name, value));

        return exception;
    }

    /// <summary>
    /// Adds a fact at <see cref="Microsoft.Extensions.Logging.LogLevel.Debug"/> and returns the same exception.
    /// </summary>
    /// <param name="exception">Exception that stores the fact.</param>
    /// <param name="name">Fact name.</param>
    /// <param name="value">Fact value.</param>
    public static Exception AndDebugFactIs(this Exception exception, string name, object? value)
    {
        var logData = new ExceptionLogData(exception);

        logData.AddFact(FactBuilding.CreateDebug(name, value));

        return exception;
    }

    /// <summary>
    /// Copies facts from the current scope onto the exception and returns the same exception.
    /// </summary>
    /// <param name="exception">Exception that stores the facts.</param>
    /// <param name="fluentLogger">Logger whose open scopes are copied.</param>
    public static Exception AndScopedFacts(this Exception exception, IFluentLogger fluentLogger)
    {
        var logData = new ExceptionLogData(exception);

        var scopedFacts = fluentLogger.GetCurrentScope();
        logData.AddFactRange(scopedFacts);

        return exception;
    }
}