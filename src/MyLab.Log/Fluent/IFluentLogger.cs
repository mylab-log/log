using MyLab.Log.Core;

namespace MyLab.Log.Fluent;

public interface IFluentLogger
{
    FluentLogExpression Debug(string message);
    FluentLogExpression Action(string message);
    FluentLogExpression Warning(string message, Exception? reasonException = null);
    FluentLogExpression Error(string message, Exception? reasonException = null);
    FluentLogExpression Error(Exception reasonException);

    FluentScopeExpression Scope();
    IDisposable BeginScope(string factName, object? factValue);
    IDisposable BeginScope(LogFact fact, params LogFact[] facts);

    LogFactCollection GetCurrentScope();
}

public interface IFluentLogger<TCat> : IFluentLogger; 