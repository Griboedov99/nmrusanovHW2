using nmrusanovHW2.Domain.Interfaces;

namespace nmrusanovHW2.Application.Commands.Decorators;

public class TimingCommandDecorator : ICommand
{
    private readonly ICommand _decorated;
    private readonly IStopwatch _stopwatch;

    public TimingCommandDecorator(ICommand decorated, IStopwatch stopwatch)
    {
        _decorated = decorated;
        _stopwatch = stopwatch;
    }

    public async Task ExecuteAsync()
    {
        _stopwatch.Start();
        await _decorated.ExecuteAsync();
        _stopwatch.Stop();
        Console.WriteLine($"Command executed in {_stopwatch.ElapsedMilliseconds}ms");
    }
}
