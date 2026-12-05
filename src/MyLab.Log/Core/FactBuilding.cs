using MyLab.Log.Fluent;
using System.Linq.Expressions;
using Microsoft.Extensions.Logging;

namespace MyLab.Log.Core;

static class FactBuilding
{
    public static LogFact CreateCondition(Expression<Func<bool>> condition)
    {
        if (condition == null) throw new ArgumentNullException(nameof(condition));
        return CreateCondition(ExtressionTools.ExpressionToString(condition));
    }

    public static LogFact CreateCondition(string condition)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(condition);
        return Create(PredefinedFacts.Conditions, condition);
    }

    public static LogFact Create(string name, object? value, LogLevel level = LogLevel.None)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return new LogFact(name, value, level);
    }

    public static LogFact CreateDebug(string name, object? value)
        => Create(name, value, LogLevel.Debug);

}