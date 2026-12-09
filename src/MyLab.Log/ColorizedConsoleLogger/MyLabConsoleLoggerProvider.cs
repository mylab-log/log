using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace MyLab.Log.ColorizedConsoleLogger;

[ProviderAlias("MyLab")]
class MyLabConsoleLoggerProvider
(
    IOptionsMonitor<MyLabLogOptions> options,
    IOptionsMonitor<LoggerFilterOptions> filterOptions
) : ILoggerProvider, ISupportExternalScope
{
    IExternalScopeProvider? _scopeProvider;

    public ILogger CreateLogger(string categoryName)
    {
        return new MyLabConsoleLogger
            (
                categoryName, 
                () => _scopeProvider, 
                options,
                filterOptions
            );
    }

    public void Dispose() { }
    public void SetScopeProvider(IExternalScopeProvider scopeProvider) => _scopeProvider = scopeProvider;
}