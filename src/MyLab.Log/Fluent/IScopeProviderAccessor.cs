using Microsoft.Extensions.Logging;

namespace MyLab.Log.Fluent;

public interface IScopeProviderAccessor
{
    IExternalScopeProvider? ScopeProvider { get; }
}