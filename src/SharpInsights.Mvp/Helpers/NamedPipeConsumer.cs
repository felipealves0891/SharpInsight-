using System;
using System.IO.Pipes;
using System.Runtime.CompilerServices;

namespace SharpInsights.Mvp.Helpers;

public sealed class NamedPipeConsumer : IDisposable
{
    private readonly NamedPipeClientStream _client;
    private readonly StreamReader _reader;
    private readonly CancellationTokenSource _cancellationTokenSource;
    private Task? _task;

    public NamedPipeConsumer(string consumerName)
    {
        _client = new NamedPipeClientStream(".", consumerName, PipeDirection.In);
        _reader = new StreamReader(_client);
        _cancellationTokenSource = new CancellationTokenSource();
    }

    public void Consume(Action<string> action)
    {
        _task = Task.Run(async () => await ConsumeAsync(action, _cancellationTokenSource.Token));
    }

    private async Task ConsumeAsync(Action<string> action, CancellationToken token)
    {
        Console.WriteLine("[NamedPipeConsumer] initialize...");
        _client.Connect();
        Console.WriteLine("[NamedPipeConsumer] Connect...");

        token.ThrowIfCancellationRequested();
        while (!token.IsCancellationRequested)
        {
            if (!_client.IsConnected)
                continue;

            var text = await _reader.ReadLineAsync(token);
            if (text is null)
            {
                Console.WriteLine("[NamedPipeConsumer] Consume receive text null...");
                continue;
            }

            action(text);
        }
    }

    public void Dispose()
    {
        if (_client is not null)
            _client.Dispose();

        _cancellationTokenSource.Cancel();
        if (_task is not null)
            _task.Wait(500);
    }
}
