using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging.Configuration;
using MyLab.Log.ColorizedConsoleLogger;

#pragma warning disable IDE0130
namespace Microsoft.Extensions.Logging;
#pragma warning restore IDE0130

/// <summary>
/// Extensions for <see cref="ILoggingBuilder"/>
/// </summary>
public static class LoggingBuilderExtensions
{
    extension(ILoggingBuilder builder)
    {
        /// <summary>
        /// Adds MyLab console logger
        /// </summary>
        public ILoggingBuilder AddMyLabConsole()
        {
            builder.AddConfiguration();

            builder.Services.TryAddEnumerable(
                ServiceDescriptor.Singleton<ILoggerProvider, MyLabConsoleLoggerProvider>());

            LoggerProviderOptions.RegisterProviderOptions<MyLabLogOptions, MyLabConsoleLoggerProvider>(builder.Services);


            return builder;
        }

        /// <summary>
        /// Configures <see cref="MyLabLogOptions"/> for the MyLab console logger.
        /// </summary>
        /// <param name="configure">Options update.</param>
        public ILoggingBuilder ConfigureMyLabConsole(Action<MyLabLogOptions> configure)
        {
            builder.Services.Configure(configure);
            return builder;
        }
    }
}