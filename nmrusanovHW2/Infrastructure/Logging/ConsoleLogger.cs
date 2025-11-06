using nmrusanovHW2.Domain.Interfaces;

namespace nmrusanovHW2.Infrastructure.Logging;

public class ConsoleLogger : ILogger
{
    public void Log(string message)
    {
        Console.WriteLine($"[LOG] {DateTime.Now:yyyy-MM-dd HH:mm:ss}: {message}");
    }
}
