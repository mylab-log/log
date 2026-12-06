using MyLab.Log.Core;
using System.Linq.Expressions;
using MyLab.Log.Fluent;

namespace MyLab.Log.ExceptionModel;

public static class ExceptionExtensions
{
    public static Exception AndFactIs(this Exception exception, Expression<Func<bool>> condition)
    {
        var logData = new ExceptionLogData(exception);
        
        logData.AddFact(FactBuilding.CreateCondition(condition));

        return exception;
    }

    public static Exception AndFactIs(this Exception exception, string condition)
    {
        var logData = new ExceptionLogData(exception);

        logData.AddFact(FactBuilding.CreateCondition(condition));

        return exception;
    }

    public static Exception AndFactIs(this Exception exception, string name, object? value)
    {
        var logData = new ExceptionLogData(exception);

        logData.AddFact(FactBuilding.Create(name, value));

        return exception;
    }

    public static Exception AndConditionalFactIs(this Exception exception, string name, object? value, Func<bool> condition)
    {
        if (condition == null) throw new ArgumentNullException(nameof(condition));
        if (!condition()) return exception;

        var logData = new ExceptionLogData(exception);

        logData.AddFact(FactBuilding.Create(name, value));

        return exception;
    }

    public static Exception AndDebugFactIs(this Exception exception, string name, object? value)
    {
        var logData = new ExceptionLogData(exception);

        logData.AddFact(FactBuilding.CreateDebug(name, value));

        return exception;
    }

    public static Exception AndScopedFacts(this Exception exception, IFluentLogger fluentLogger)
    {
        var logData = new ExceptionLogData(exception);

        var scopedFacts = fluentLogger.GetCurrentScope();
        logData.AddFactRange(scopedFacts);

        return exception;
    }
}