using System.Collections.Concurrent;

namespace AircraftIndustry.Logging;

public class BackgroundLogger
{
    private readonly BlockingCollection<string> _messages = new();

    private readonly Logger _logger;

    private readonly Thread _thread;

    public BackgroundLogger(Logger logger)
    {
        _logger = logger;
        _thread = new Thread(ProcessMessages) { IsBackground = true };
        _thread.Start();
    }

    public void Enqueue(string message)
    {
        _messages.Add(message);
    }

    public void Complete()
    {
        _messages.CompleteAdding();
        _thread.Join();
    }

    private void ProcessMessages()
    {
        foreach (string message in _messages.GetConsumingEnumerable())
        {
            _logger.Log($"[поток логирования {Environment.CurrentManagedThreadId}] {message}");
        }
    }
}
