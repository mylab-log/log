using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace MyLab.Log.Fluent;

partial class FluentLogger : ILoggerProvider, ISupportExternalScope
{
    private IExternalScopeProvider? _scopeProvider;
    ILogger ILoggerProvider.CreateLogger(string categoryName) => NullLogger.Instance;

    void ISupportExternalScope.SetScopeProvider(IExternalScopeProvider scopeProvider)
    {
        _scopeProvider = scopeProvider;
    }

    public void Dispose(){}
}