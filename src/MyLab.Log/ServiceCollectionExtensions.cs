#pragma warning disable IDE0130
using Microsoft.Extensions.Logging;
using MyLab.Log.Fluent;

namespace Microsoft.Extensions.DependencyInjection;
#pragma warning restore IDE0130

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddFluentLoggger(this IServiceCollection services)
    {
        var scopeProviderAccessor = new ScopeProviderAccessor();
        return services.AddSingleton<ILoggerProvider>(scopeProviderAccessor)
            .AddSingleton<IScopeProviderAccessor>(scopeProviderAccessor)
            .AddSingleton(typeof(IFluentLogger<>), typeof(FluentLogger<>));
    }
}