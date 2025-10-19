namespace Backend.Tools.Logging;

public class CustomConsoleLoggerOptions
{
    public string TimestampFormat { get; set; } = "yyyy-MM-dd HH:mm:ss:fff";
    public LogLevel MinLogLevel { get; set; } = LogLevel.Information;
    public bool UseColors { get; set; } = true;
}
