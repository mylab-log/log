#pragma warning disable IDE0130
using Microsoft.Extensions.Logging;
using MyLab.Log.Fluent;

namespace Microsoft.Extensions.DependencyInjection;
#pragma warning restore IDE0130

/// <summary>
/// Extensions for <see cref="IServiceCollection"/>.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="IFluentLogger{TCat}"/> and the scope provider shared by fluent loggers.
    /// </summary>
    /// <param name="services">Service collection.</param>
    public static IServiceCollection AddFluentLoggger(this IServiceCollection services)
    {
        var scopeProviderAccessor = new ScopeProviderAccessor();
        return services.AddSingleton<ILoggerProvider>(scopeProviderAccessor)
            .AddSingleton<IScopeProviderAccessor>(scopeProviderAccessor)
            .AddSingleton(typeof(IFluentLogger<>), typeof(FluentLogger<>));
    }
}