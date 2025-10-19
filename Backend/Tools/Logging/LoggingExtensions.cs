using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging.Configuration;

namespace Backend.Tools.Logging;

public static class LoggingExtensions
{
    /**
     * <summary>Customizes the Custom Console as a Logger.</summary>
     * <param name="builder">The <see cref="ILoggingBuilder"/> which creates the Logger</param>
     * <returns>Returns a configured and enriched <see cref="ILoggingBuilder"/></returns>
     */
    public static ILoggingBuilder AddCustomConsole(this ILoggingBuilder builder)
    {
        builder.AddConfiguration();

        builder.Services.TryAddEnumerable(
            ServiceDescriptor.Singleton<ILoggerProvider, CustomConsoleLoggerProvider>());

        LoggerProviderOptions.RegisterProviderOptions<CustomConsoleLoggerOptions, CustomConsoleLoggerProvider>(builder.Services);

        return builder;
    }

    /**
     * <summary>Customizes the Custom Console as a Logger with a custom configuration.</summary>
     * <param name="builder">The <see cref="ILoggingBuilder"/> which creates the Logger</param>
     * <param name="configure">The Configuration for the Logger</param>
     * <returns>Returns a configured and enriched <see cref="ILoggingBuilder"/></returns>
     */
    public static ILoggingBuilder AddCustomConsole(this ILoggingBuilder builder, Action<CustomConsoleLoggerOptions> configure)
    {
        builder.AddCustomConsole();
        builder.Services.Configure(configure);

        return builder;
    }
}
