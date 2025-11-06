namespace nmrusanovHW2.Domain.Interfaces;

public interface IStopwatch
{
    void Start();
    void Stop();
    long ElapsedMilliseconds { get; }
}
