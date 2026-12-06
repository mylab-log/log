using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace MyLab.Log.Fluent;

class ScopeProviderAccessor : IScopeProviderAccessor, ILoggerProvider, ISupportExternalScope
{
    public IExternalScopeProvider? ScopeProvider { get; private set; }

    ILogger ILoggerProvider.CreateLogger(string categoryName) 
        => NullLogger.Instance;

    void ISupportExternalScope.SetScopeProvider(IExternalScopeProvider scopeProvider)
        => ScopeProvider = scopeProvider;

    public void Dispose() { }
}