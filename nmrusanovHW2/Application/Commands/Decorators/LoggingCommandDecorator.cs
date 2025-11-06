using nmrusanovHW2.Domain.Interfaces;

namespace nmrusanovHW2.Application.Commands.Decorators;

public class LoggingCommandDecorator : ICommand
{
    private readonly ICommand _decorated;
    private readonly ILogger _logger;

    public LoggingCommandDecorator(ICommand decorated, ILogger logger)
    {
        _decorated = decorated;
        _logger = logger;
    }

    public async Task ExecuteAsync()
    {
        _logger.Log("Starting command execution");
        await _decorated.ExecuteAsync();
        _logger.Log("Command execution completed");
    }
}
