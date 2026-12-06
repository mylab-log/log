using MyLab.Log.Core;
using System.Linq.Expressions;
using Microsoft.Extensions.Logging;

namespace MyLab.Log.Fluent;

public record FluentScopeExpression(ILogger Logger, LogFactCollection? Facts = null)
{
    public FluentScopeExpression AndFactIs(Expression<Func<bool>> condition)
        => AndFactIs(FactBuilding.CreateCondition(condition));

    public FluentScopeExpression AndFactIs(string condition)
        => AndFactIs(FactBuilding.CreateCondition(condition));

    public FluentScopeExpression AndFactIs(string name, object? value)
        => AndFactIs(FactBuilding.Create(name, value));
    
    public FluentScopeExpression AndConditionalFactIs(string name, object? value, Func<bool> condition)
    {
        if (condition == null) throw new ArgumentNullException(nameof(condition));

        return condition()
            ? AndFactIs(new LogFact(name, value))
            : this;
    }

    public FluentScopeExpression AndDebugFactIs(string name, object? value)
        => AndFactIs(FactBuilding.CreateDebug(name, value));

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