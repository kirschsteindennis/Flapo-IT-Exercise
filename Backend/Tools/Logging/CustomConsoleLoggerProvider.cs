using Microsoft.Extensions.Options;

namespace Backend.Tools.Logging;

public class CustomConsoleLoggerProvider : ILoggerProvider
{
    private readonly IDisposable _onChangeToken;
    private CustomConsoleLoggerOptions _currentOptions;

    public CustomConsoleLoggerProvider(IOptionsMonitor<CustomConsoleLoggerOptions> options)
    {
        _onChangeToken = options.OnChange(updatedOptions => _currentOptions = updatedOptions);
        _currentOptions = options.CurrentValue;
    }

    public ILogger CreateLogger(string categoryName)
    {
        return new CustomConsoleLogger(categoryName, () => _currentOptions);
    }

    public void Dispose()
    {
        _onChangeToken?.Dispose();
    }
}
