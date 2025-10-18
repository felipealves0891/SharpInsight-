using System;
using System.Collections.Concurrent;
using System.IO.Pipes;

namespace SharpInsights.Mvp.Profiler.Helpers;

public sealed class DataPublisherHelper : IDisposable
{
    private readonly NamedPipeServerStream _server;
    private readonly StreamWriter _writer;
    private readonly Timer _timer;
    private readonly ConcurrentQueue<string> _queue;
    private readonly CorProfilerCallback11 _profiler;
    private bool _sending;

    internal DataPublisherHelper(CorProfilerCallback11 profiler, string consumerName)
    {
        _server = new NamedPipeServerStream(consumerName, PipeDirection.Out);
        _server.WaitForConnection();

        _writer = new StreamWriter(_server);
        _writer.AutoFlush = true;

        _sending = true;
        _timer = new Timer(OnTick, true, 0, 500);
        _queue = new ConcurrentQueue<string>();
        _profiler = profiler;
    }

    public void Publish(string message)
    {
        _queue.Enqueue(message);
    }

    private void OnTick(object? _)
    {
        _profiler.Loggger.Information("[DataPublisherHelper.OnTick] Callee with sending {}...", _sending ? "Enable" : "Disable");
        if (_sending is false)
            return;
            
        try
        {
            _sending = false;
            while (_queue.TryDequeue(out var message))
                _writer.WriteLine(message);
        }
        finally
        {
            _sending = true;
        }
        
    }

    public void Dispose()
    {
        if (_server is not null)
        {
            _server.Dispose();
        }
    }
}
