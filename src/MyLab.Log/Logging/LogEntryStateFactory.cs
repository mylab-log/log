using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using MyLab.Log.Core;
using MyLab.Log.ExceptionModel;
using MyLab.Log.Scopes;

namespace MyLab.Log.Logging;

static class LogEntryStateFactory
{
    static readonly FactScopeEnricher ScopeEnricher = new();

    public static LogState Create<TState>(
        in LogEntry<TState> logEntry,
        IExternalScopeProvider? scopeProvider,
        LogLevel minimumFactLevel)
    {
        var logState = Prepare(logEntry);

        if (scopeProvider != null)
            Enrich(logState, scopeProvider);

        logState.Properties.Facts.RemoveAll(fact => fact.Level != LogLevel.None && fact.Level < minimumFactLevel);

        return logState;
    }

    static LogState Prepare<TState>(in LogEntry<TState> logEntry)
    {
        if (logEntry.State is LogState logState)
            return logState;

        var message = logEntry.Formatter(logEntry.State, null);
        logState = new LogState(message);

        if (logEntry.Exception != null)
            logState.Properties.Exception = ExceptionDescription.Create(logEntry.Exception);

        return logState;
    }

    static void Enrich(LogState logState, IExternalScopeProvider scopeProvider)
    {
        var scopes = new List<object>();

        scopeProvider.ForEachScope((scope, state) =>
        {
            if (scope != null)
                state.Add(scope);
        }, scopes);

        ScopeEnricher.Enrich(scopes, logState);
    }
}
