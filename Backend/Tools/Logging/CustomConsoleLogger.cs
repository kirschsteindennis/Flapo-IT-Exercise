namespace Backend.Tools.Logging;

public class CustomConsoleLogger(string categoryName, Func<CustomConsoleLoggerOptions> getOptions) : ILogger
{
    private readonly string _categoryName = categoryName;
    private readonly Func<CustomConsoleLoggerOptions> _getOptions = getOptions;

    public IDisposable BeginScope<TState>(TState state) where TState : notnull
    {
        return null!;
    }

    public bool IsEnabled(LogLevel logLevel)
    {
        return logLevel >= _getOptions().MinLogLevel;
    }

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel))
            return;

        string message = formatter(state, exception);
        if (string.IsNullOrEmpty(message) && exception == null)
            return;

        CustomConsoleLoggerOptions options = _getOptions();
        string timestamp = DateTime.Now.ToString(options.TimestampFormat);
        string logLevelString = logLevel.ToString().ToUpper().PadRight(7);

        string traceId = GetTraceId(state);

        string logMessage = $"[{timestamp}] [{logLevelString}] [{traceId}] {message}";

        if (exception != null)
            logMessage += $" - {exception}";

        ConsoleColor originalColor = Console.ForegroundColor;
        try
        {
            Console.ForegroundColor = GetLogLevelColor(logLevel);
            Console.WriteLine(logMessage);
        }
        finally
        {
            Console.ForegroundColor = originalColor;
        }
    }

    /**
     * <summary>Extracts the TraceId from the State</summary>
     * <returns>Returns the TraceId as a <see cref="string"/></returns>
     */
    private static string GetTraceId<TState>(TState state)
    {
        if (state is IReadOnlyList<KeyValuePair<string, object>> properties)
            foreach (KeyValuePair<string, object> property in properties)
                if (property.Key == "TraceId" || property.Key == "traceId")
                    return property.Value?.ToString() ?? "N/A";

        return "N/A";
    }

    /**
     * <summary>Changes the Color of the Log Message, depending on the <see cref="LogLevel"/> of the message</summary>
     * <param name="logLevel">The <see cref="LogLevel"/> of the Message</param>
     * <returns>Returns a <see cref="ConsoleColor"/> based on the <see cref="LogLevel"/> of the message</returns>
     */
    private static ConsoleColor GetLogLevelColor(LogLevel logLevel)
    {
        return logLevel switch
        {
            LogLevel.Trace => ConsoleColor.DarkGray,
            LogLevel.Debug => ConsoleColor.Gray,
            LogLevel.Information => ConsoleColor.White,
            LogLevel.Warning => ConsoleColor.Yellow,
            LogLevel.Error => ConsoleColor.Red,
            LogLevel.Critical => ConsoleColor.DarkRed,
            _ => ConsoleColor.White
        };
    }
}
