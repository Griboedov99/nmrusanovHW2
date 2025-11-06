using nmrusanovHW2.Domain.Interfaces;
using System.Diagnostics;

namespace nmrusanovHW2.Infrastructure.Diagnostics;

public class StopwatchAdapter : IStopwatch
{
    private readonly Stopwatch _stopwatch = new();

    public void Start() => _stopwatch.Start();
    public void Stop() => _stopwatch.Stop();
    public long ElapsedMilliseconds => _stopwatch.ElapsedMilliseconds;
}
