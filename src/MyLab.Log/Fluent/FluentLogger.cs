using Microsoft.Extensions.Logging;
using MyLab.Log.Core;

namespace MyLab.Log.Fluent;

class FluentLogger(ILogger logger, IScopeProviderAccessor scopeProviderAccessor) : IFluentLogger
{
    public ILogger UnderlineLogger => logger;

    public FluentLogExpression Debug(string message) => new (logger, message, LogLevel.Debug);

    public FluentLogExpression Action(string message) => new(logger, message, LogLevel.Information);

    public FluentLogExpression Warning(string message, Exception? reasonException = null) 
        => new(logger, message, LogLevel.Warning, reasonException);

    public FluentLogExpression Error(string message, Exception? reasonException = null)
        => new(logger, message, LogLevel.Error, reasonException);

    public FluentLogExpression Error(Exception reasonException)
        => new(logger, reasonException.Message, LogLevel.Error, reasonException);

    public FluentScopeExpression Scope() => new (logger);

    public IDisposable BeginScope(string factName, object? factValue)
        => BeginScope(new LogFact(factName, factValue));

    public IDisposable BeginScope(LogFact fact, params LogFact[] facts)
        => new FluentScopeExpression(logger, [fact, .. facts])
            .Begin();

    public LogFactCollection GetCurrentScope()
    {
        var sp = scopeProviderAccessor.ScopeProvider;
        if (sp == null)
            throw new InvalidOperationException("Scope provider is not available");

        var scopeFacts = new LogFactCollection();
        sp.ForEachScope((scope, state) =>
        {
            if(scope is LogFactCollection fColl) state.AddRange(fColl);
        }, scopeFacts);

        return scopeFacts;
    }
}

class FluentLogger<TCat>(ILogger<TCat> logger, IScopeProviderAccessor scopeProviderAccessor) 
    : FluentLogger(logger, scopeProviderAccessor), IFluentLogger<TCat>;