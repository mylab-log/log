using Microsoft.Extensions.Logging;

namespace MyLab.Log.Fluent;

/// <summary>
/// Provides the scope stack shared by fluent loggers.
/// </summary>
public interface IScopeProviderAccessor
{
    /// <summary>
    /// Scope stack of the current logger factory. <see langword="null"/> until the factory sets it.
    /// </summary>
    IExternalScopeProvider? ScopeProvider { get; }
}